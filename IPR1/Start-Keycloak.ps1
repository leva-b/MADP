$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
    throw "Install Docker Desktop and start its Linux engine."
}
if (-not (Test-Path .env)) {
    function New-LocalPassword { [Guid]::NewGuid().ToString("N") + "aZ9!" }
    @(
        "POSTGRES_PASSWORD=$(New-LocalPassword)"
        "KEYCLOAK_ADMIN_PASSWORD=$(New-LocalPassword)"
        "KEYCLOAK_CLIENT_SECRET=$([Guid]::NewGuid().ToString("N"))$([Guid]::NewGuid().ToString("N"))"
        "POWER_USER_PASSWORD=$(New-LocalPassword)"
        "REGULAR_USER_PASSWORD=$(New-LocalPassword)"
    ) | Set-Content -LiteralPath .env -Encoding ascii
}
docker info --format '{{.ServerVersion}}'
if ($LASTEXITCODE -ne 0) { throw "Start Docker Desktop and wait until its engine is ready, then run this script again." }
Write-Host "Building optimized Keycloak image (the first build downloads the pinned base image)..."
docker compose build keycloak
if ($LASTEXITCODE -ne 0) { throw "Keycloak image build failed. See the build error above; PostgreSQL was not changed." }
docker compose up -d --no-build
if ($LASTEXITCODE -ne 0) { throw "Docker Compose failed." }

$ready = $false
$deadline = [DateTime]::UtcNow.AddMinutes(5)
$lastProgress = [DateTime]::MinValue
$missingCount = 0
Write-Host "Waiting for Keycloak realm (first start can take a few minutes)..."
while ([DateTime]::UtcNow -lt $deadline) {
    # Check the service first. Explicitly bypass HTTP proxies only for loopback.
    try {
        $json = curl.exe --noproxy "127.0.0.1,localhost" --connect-timeout 2 --max-time 4 --silent --fail "http://127.0.0.1:8080/realms/Leuchyshyn/.well-known/openid-configuration"
        if ($LASTEXITCODE -eq 0 -and $json) {
            $metadata = $json | ConvertFrom-Json
            if ($metadata.issuer -eq "http://localhost:8080/realms/Leuchyshyn") { $ready = $true; break }
        }
    }
    catch { }

    # Query the Docker engine by Compose labels rather than relying on compose ps
    # with a service-name filter. Temporary empty results are retried.
    $ids = @(docker ps --all --quiet --filter "label=com.docker.compose.project=madp-ipr1" --filter "label=com.docker.compose.service=keycloak")
    $listExit = $LASTEXITCODE
    $containerId = $ids | Where-Object { $_ -match '^[0-9a-f]{12,64}$' } | Select-Object -First 1
    $status = "not found yet"
    if ($listExit -eq 0 -and $containerId) {
        $missingCount = 0
        $state = docker inspect --format '{{.State.Status}}|{{.State.ExitCode}}|{{.State.OOMKilled}}' $containerId
        if ($LASTEXITCODE -eq 0 -and $state) {
            $parts = $state.Split('|')
            $status = $parts[0]
            if ($status -in @('exited', 'dead')) {
                docker compose logs --tail 35 keycloak
                throw "Keycloak stopped (exit=$($parts[1]), OOMKilled=$($parts[2])). Recreate only Keycloak: docker compose up -d --force-recreate --no-deps keycloak"
            }
        }
    } else {
        $missingCount++
        if ($missingCount -ge 5) {
            Write-Host "Keycloak container has not been found after 5 checks. Compose status:"
            docker compose ps -a
            docker compose logs --tail 35 keycloak
            throw "Keycloak container not found or Docker is unavailable. Check the Compose status above."
        }
    }

    if (([DateTime]::UtcNow - $lastProgress).TotalSeconds -ge 30) {
        Write-Host "Keycloak container: $status; waiting for OIDC metadata..."
        $lastProgress = [DateTime]::UtcNow
    }
    Start-Sleep -Seconds 3
}
if (-not $ready) {
    docker compose ps -a
    docker compose logs --tail 35 keycloak
    throw "Realm is not ready after 5 minutes. Inspect the status and log above."
}
Write-Host "Keycloak: http://localhost:8080/"
Write-Host "Wait for Keycloak: docker compose logs -f keycloak"
Write-Host "Test users (local only):"
(Get-Content .env | Where-Object { $_ -match '^POWER_USER_PASSWORD=' }) -replace '^POWER_USER_PASSWORD=', 'admin@mail.ru / '
(Get-Content .env | Where-Object { $_ -match '^REGULAR_USER_PASSWORD=' }) -replace '^REGULAR_USER_PASSWORD=', 'user@mail.ru / '
(Get-Content .env | Where-Object { $_ -match '^KEYCLOAK_ADMIN_PASSWORD=' }) -replace '^KEYCLOAK_ADMIN_PASSWORD=', 'Keycloak console: keycloak-admin / '

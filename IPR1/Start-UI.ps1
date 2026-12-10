param([switch]$NoBuild)
$ErrorActionPreference = "Stop"
$repo = Split-Path $PSScriptRoot -Parent
$envFile = Join-Path $PSScriptRoot ".env"
if (-not (Test-Path $envFile)) { throw "Run Start-Keycloak.ps1 first." }
$line = Get-Content -LiteralPath $envFile | Where-Object { $_ -match '^KEYCLOAK_CLIENT_SECRET=' } | Select-Object -First 1
if (-not $line) { throw "KEYCLOAK_CLIENT_SECRET is missing in IPR1/.env." }
# This IPR1 launcher requires the actual authentication server and API.
# All health requests are local reads; no credentials are included.
function Get-LocalJson([string]$url) {
    try {
        $json = curl.exe --noproxy "localhost,127.0.0.1" --connect-timeout 2 --max-time 6 --silent --fail $url
        if ($LASTEXITCODE -eq 0 -and $json) { return ($json | ConvertFrom-Json) }
    }
    catch { }
    return $null
}

$metadata = Get-LocalJson "http://127.0.0.1:8080/realms/Leuchyshyn/.well-known/openid-configuration"
if (-not $metadata -or $metadata.issuer -ne "http://localhost:8080/realms/Leuchyshyn") {
    throw "Keycloak is not ready on localhost:8080. Run IPR1\Start-Keycloak.ps1 in a separate terminal and wait for the test users."
}
Write-Host "Keycloak ready: http://localhost:8080/realms/Leuchyshyn"
$categories = Get-LocalJson "http://localhost:5002/api/Categories"
if (-not $categories -or $categories.successfull -ne $true) {
    throw "API is not ready on localhost:5002. Run dotnet run --project .\KR2\BSUIR_Leuchyshyn.API --launch-profile HTTP in a separate terminal from Projects."
}
Write-Host "API ready: http://localhost:5002/api/Categories"
Write-Host "Starting UI: http://localhost:5001"

$previousSecret = $env:Keycloak__ClientSecret
$env:Keycloak__ClientSecret = $line.Substring("KEYCLOAK_CLIENT_SECRET=".Length)
try {
    $argsList = @("run", "--project", (Join-Path $repo "KR1/BSUIR_Leuchyshyn.UI"), "--launch-profile", "HTTP")
    if ($NoBuild) { $argsList += "--no-build" }
    dotnet @argsList
    if ($LASTEXITCODE -ne 0) { throw "UI exited with code $LASTEXITCODE" }
}
finally { $env:Keycloak__ClientSecret = $previousSecret }

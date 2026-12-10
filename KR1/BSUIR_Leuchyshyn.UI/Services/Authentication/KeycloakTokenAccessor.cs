using System.Text.Json.Serialization;
using BSUIR_Leuchyshyn.UI.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;

namespace BSUIR_Leuchyshyn.UI.Services.Authentication;

public sealed class KeycloakTokenAccessor(HttpClient client, IHttpContextAccessor contexts, IOptions<KeycloakData> options) : ITokenAccessor
{
    private readonly KeycloakData _settings = options.Value;

    public async Task<string?> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        var context = contexts.HttpContext;
        if (context?.User.Identity?.IsAuthenticated == true)
            return await context.GetTokenAsync(CookieAuthenticationDefaults.AuthenticationScheme, "access_token");

        return await GetClientTokenAsync(cancellationToken);
    }

    public Task<string> GetClientTokenAsync(CancellationToken cancellationToken = default) =>
        RequestClientTokenAsync(null, cancellationToken);

    // Keycloak 26.8.2 enforces the dedicated scope and audience for the Admin REST API.
    public Task<string> GetAdminTokenAsync(CancellationToken cancellationToken = default) =>
        RequestClientTokenAsync("kc-admin-api", cancellationToken);

    private async Task<string> RequestClientTokenAsync(string? scope, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_settings.ClientSecret))
            throw new InvalidOperationException("Не настроен секрет клиента Keycloak.");

        var fields = new Dictionary<string, string>
        {
            ["client_id"] = _settings.ClientId,
            ["client_secret"] = _settings.ClientSecret,
            ["grant_type"] = "client_credentials"
        };
        if (scope is not null) fields["scope"] = scope;
        using var content = new FormUrlEncodedContent(fields);
        using var response = await client.PostAsync(_settings.TokenEndpoint, content, cancellationToken);
        response.EnsureSuccessStatusCode();
        var token = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken: cancellationToken);
        return !string.IsNullOrWhiteSpace(token?.AccessToken)
            ? token.AccessToken : throw new InvalidOperationException("Keycloak не вернул access_token.");
    }

    private sealed class TokenResponse
    {
        public TokenResponse() { }
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }
    }
}

namespace BSUIR_Leuchyshyn.UI.Models;

public sealed class KeycloakData
{
    public const string Scheme = "OpenIdConnect";
    public string Host { get; set; } = "http://localhost:8080";
    public string Realm { get; set; } = "Leuchyshyn";
    public string ClientId { get; set; } = "LeuchyshynUiClient";
    public string Audience { get; set; } = "LeuchyshynApi";
    public string ClientSecret { get; set; } = "";
    public string Authority => $"{Host.TrimEnd('/')}/realms/{Realm}";
    public string TokenEndpoint => $"{Authority}/protocol/openid-connect/token";
    public string UsersEndpoint => $"{Host.TrimEnd('/')}/admin/realms/{Realm}/users";
}

namespace BSUIR_Leuchyshyn.API.Models;

public sealed class AuthServerData
{
    public string Host { get; set; } = "http://localhost:8080";
    public string Realm { get; set; } = "Leuchyshyn";
    public string Audience { get; set; } = "LeuchyshynApi";
    public string Authority => $"{Host.TrimEnd('/')}/realms/{Realm}";
}

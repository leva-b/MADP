namespace BSUIR_Leuchyshyn.UI.Services.Authentication;

public interface ITokenAccessor
{
    Task<string?> GetAccessTokenAsync(CancellationToken cancellationToken = default);
    Task<string> GetClientTokenAsync(CancellationToken cancellationToken = default);
    Task<string> GetAdminTokenAsync(CancellationToken cancellationToken = default);
}

namespace BSUIR_Leuchyshyn.UI.Services.Authentication;

public interface IAuthService
{
    Task<(bool Result, string ErrorMessage)> RegisterUserAsync(string email, string password,
        IFormFile? avatar, CancellationToken cancellationToken = default);
}

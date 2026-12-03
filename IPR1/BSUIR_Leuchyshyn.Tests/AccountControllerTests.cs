using BSUIR_Leuchyshyn.UI.Controllers;
using BSUIR_Leuchyshyn.UI.Models;
using BSUIR_Leuchyshyn.UI.Services.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Xunit;

namespace BSUIR_Leuchyshyn.Tests;

public class AccountControllerTests
{
    private static AccountController MakeController(FakeAuth auth)
    {
        var context = new DefaultHttpContext();
        return new AccountController(auth)
        {
            ControllerContext = new ControllerContext { HttpContext = context },
            TempData = new TempDataDictionary(context, new EmptyTempDataProvider())
        };
    }

    [Fact]
    public void RegisterGet_ReturnsForm()
    {
        var result = MakeController(new FakeAuth(true)).Register();
        Assert.IsType<RegisterUserViewModel>(Assert.IsType<ViewResult>(result).Model);
    }

    [Fact]
    public async Task InvalidModel_DoesNotCreateUser()
    {
        var auth = new FakeAuth(true);
        var controller = MakeController(auth);
        controller.ModelState.AddModelError(nameof(RegisterUserViewModel.Email), "Invalid email");
        var result = await controller.Register(new RegisterUserViewModel(), default);

        Assert.IsType<ViewResult>(result);
        Assert.Equal(0, auth.Calls);
    }

    [Fact]
    public async Task RegistrationSuccess_RedirectsToConfirmation()
    {
        var auth = new FakeAuth(true);
        var controller = MakeController(auth);
        var result = await controller.Register(new RegisterUserViewModel
        {
            Email = "new@example.com", Password = "Password123", ConfirmPassword = "Password123"
        }, default);

        Assert.Equal("Registered", Assert.IsType<RedirectToActionResult>(result).ActionName);
        Assert.Equal(1, auth.Calls);
    }

    [Fact]
    public async Task RegistrationFailure_ClearsPasswordAndShowsError()
    {
        var auth = new FakeAuth(false);
        var controller = MakeController(auth);
        var model = new RegisterUserViewModel { Email = "duplicate@example.com", Password = "Password123", ConfirmPassword = "Password123" };

        Assert.IsType<ViewResult>(await controller.Register(model, default));
        Assert.False(controller.ModelState.IsValid);
        Assert.Empty(model.Password);
        Assert.Empty(model.ConfirmPassword);
        Assert.Equal(1, auth.Calls);
    }

    private sealed class FakeAuth(bool result) : IAuthService
    {
        public int Calls { get; private set; }
        public Task<(bool Result, string ErrorMessage)> RegisterUserAsync(string email, string password,
            IFormFile? avatar, CancellationToken cancellationToken = default)
        {
            Calls++;
            return Task.FromResult((result, result ? "" : "Пользователь уже существует"));
        }
    }

    private sealed class EmptyTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();
        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}

using BSUIR_Leuchyshyn.UI.Models;
using BSUIR_Leuchyshyn.UI.Services.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Leuchyshyn.UI.Controllers;

[AllowAnonymous]
public class AccountController(IAuthService auth) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        var destination = Url.IsLocalUrl(returnUrl) ? returnUrl! : Url.Action("Index", "Home")!;
        return Challenge(new AuthenticationProperties { RedirectUri = destination },
            KeycloakData.Scheme);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout() => SignOut(
        new AuthenticationProperties { RedirectUri = Url.Action("Index", "Home")! },
        CookieAuthenticationDefaults.AuthenticationScheme, KeycloakData.Scheme);

    [HttpGet]
    public IActionResult Register() => User.Identity?.IsAuthenticated == true
        ? RedirectToAction("Index", "Home") : View(new RegisterUserViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterUserViewModel user, CancellationToken cancellationToken)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        if (user.Avatar is { Length: > 5 * 1024 * 1024 })
            ModelState.AddModelError(nameof(user.Avatar), "Размер аватара не должен превышать 5 МБ.");
        if (ModelState.IsValid)
        {
            var result = await auth.RegisterUserAsync(user.Email, user.Password, user.Avatar, cancellationToken);
            if (result.Result)
            {
                TempData["RegistrationMessage"] = "Регистрация завершена. Войдите с новым email и паролем.";
                return RedirectToAction("Registered");
            }
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
        }

        user.Password = user.ConfirmPassword = "";
        ModelState.SetModelValue(nameof(user.Password), null, null);
        ModelState.SetModelValue(nameof(user.ConfirmPassword), null, null);
        return View(user);
    }

    [HttpGet]
    public IActionResult Registered() => View();

    [HttpGet]
    public IActionResult Denied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    [HttpGet]
    public IActionResult LoginError()
    {
        Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        return View();
    }
}

using BSUIR_Leuchyshyn.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Leuchyshyn.UI.Controllers;

public class HomeController : Controller
{
    private const string Title = "Контрольная работа №1";

    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = Title;
        return View(new PracticeForm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(PracticeForm form)
    {
        ViewData["Title"] = Title;
        ViewData["FormAccepted"] = ModelState.IsValid;
        form.Password = null;
        ModelState.Remove(nameof(PracticeForm.Password));

        return View(form);
    }
}

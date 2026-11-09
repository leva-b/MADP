using BSUIR_Leuchyshyn.UI.Models;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Leuchyshyn.UI.ViewComponents;

public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View(new CartSummary(0m, 0));
    }
}

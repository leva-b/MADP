using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.Domain.Models;
using BSUIR_Leuchyshyn.UI.Services.CategoryService;
using BSUIR_Leuchyshyn.UI.Services.ProductService;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Leuchyshyn.UI.Controllers;

public class ProductController(IProductService products, ICategoryService categories) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? category, int pageNo = 1)
    {
        ViewData["Title"] = "Меню кафе";

        var categoryResponse = await categories.GetCategoryListAsync();
        var productResponse = await products.GetProductListAsync(category, pageNo);
        var categoryList = categoryResponse.Data ?? new List<Category>();

        ViewData["Categories"] = categoryList;
        ViewData["CurrentCategory"] = categoryList.FirstOrDefault(item => item.NormalizedName == category)?.Name ?? "Все категории";
        ViewData["Category"] = category;
        ViewData["Error"] = productResponse.ErrorMessage ?? categoryResponse.ErrorMessage;

        return View(productResponse.Data ?? new ListModel<Dish>());
    }
}

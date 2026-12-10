using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.UI.Services.CategoryService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BSUIR_Leuchyshyn.UI.Areas.Admin.Pages;

public abstract class DishFormPageModel(ICategoryService categories) : PageModel
{
    [BindProperty]
    public Dish Dish { get; set; } = new();

    [BindProperty]
    public IFormFile? Image { get; set; }

    protected async Task LoadCategoriesAsync()
    {
        var response = await categories.GetCategoryListAsync();
        ViewData["CategoryOptions"] = new SelectList(response.Data ?? new List<Category>(),
            nameof(Category.Id), nameof(Category.Name), Dish.CategoryId);
        if (!response.Successfull)
            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось получить категории.");
    }

    protected void ValidateImage()
    {
        if (Image is not null && Image.Length > 5 * 1024 * 1024)
            ModelState.AddModelError(nameof(Image), "Выберите изображение размером не более 5 МБ.");
    }
}

using BSUIR_Leuchyshyn.UI.Services.CategoryService;
using BSUIR_Leuchyshyn.UI.Services.ProductService;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Leuchyshyn.UI.Areas.Admin.Pages;

public class EditModel(IProductService products, ICategoryService categories) : DishFormPageModel(categories)
{
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var response = await products.GetProductByIdAsync(id);
        if (!response.Successfull || response.Data is null)
            return NotFound(response.ErrorMessage ?? "Блюдо не найдено.");

        Dish = response.Data;
        await LoadCategoriesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Dish.Id = id;
        ValidateImage();
        if (ModelState.IsValid)
        {
            var response = await products.UpdateProductAsync(id, Dish, Image);
            if (response.Successfull)
                return RedirectToPage("./Index");

            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось сохранить изменения.");
        }

        var existing = await products.GetProductByIdAsync(id);
        Dish.Image = existing.Data?.Image;
        await LoadCategoriesAsync();
        return Page();
    }
}

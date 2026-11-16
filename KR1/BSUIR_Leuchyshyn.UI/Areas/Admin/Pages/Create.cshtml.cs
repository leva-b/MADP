using BSUIR_Leuchyshyn.UI.Services.CategoryService;
using BSUIR_Leuchyshyn.UI.Services.ProductService;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Leuchyshyn.UI.Areas.Admin.Pages;

public class CreateModel(IProductService products, ICategoryService categories) : DishFormPageModel(categories)
{
    public async Task OnGetAsync() => await LoadCategoriesAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        ValidateImage();
        if (ModelState.IsValid)
        {
            var response = await products.CreateProductAsync(Dish, Image);
            if (response.Successfull)
                return RedirectToPage("./Index");

            ModelState.AddModelError(string.Empty, response.ErrorMessage ?? "Не удалось добавить блюдо.");
        }

        await LoadCategoriesAsync();
        return Page();
    }
}

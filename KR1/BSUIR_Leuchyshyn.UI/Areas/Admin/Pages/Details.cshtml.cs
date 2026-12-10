using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.UI.Services.ProductService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BSUIR_Leuchyshyn.UI.Areas.Admin.Pages;

public class DetailsModel(IProductService service) : PageModel
{
    public Dish Dish { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var response = await service.GetProductByIdAsync(id);
        if (!response.Successfull || response.Data is null)
            return NotFound(response.ErrorMessage ?? "Блюдо не найдено.");

        Dish = response.Data;
        return Page();
    }
}

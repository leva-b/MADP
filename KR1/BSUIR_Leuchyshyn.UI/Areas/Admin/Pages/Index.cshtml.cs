using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.Domain.Models;
using BSUIR_Leuchyshyn.UI.Services.ProductService;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BSUIR_Leuchyshyn.UI.Areas.Admin.Pages;

public class IndexModel(IProductService service) : PageModel
{
    public ListModel<Dish> Products { get; private set; } = new();
    public string? ErrorMessage { get; private set; }

    public async Task OnGetAsync(int pageNo = 1)
    {
        var response = await service.GetProductListAsync(null, pageNo);
        Products = response.Data ?? new ListModel<Dish>();
        ErrorMessage = response.ErrorMessage;
    }
}

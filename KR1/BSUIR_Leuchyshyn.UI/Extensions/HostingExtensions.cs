using BSUIR_Leuchyshyn.UI.Models;
using BSUIR_Leuchyshyn.UI.Services;
using BSUIR_Leuchyshyn.UI.Services.CategoryService;
using BSUIR_Leuchyshyn.UI.Services.FileService;
using BSUIR_Leuchyshyn.UI.Services.ProductService;

namespace BSUIR_Leuchyshyn.UI.Extensions;

public static class HostingExtensions
{
    public static void RegisterCustomServices(this WebApplicationBuilder builder)
    {
        var uriData = builder.Configuration.GetSection("UriData").Get<UriData>() ?? new UriData();
        var address = new Uri(uriData.ApiUri.TrimEnd('/') + "/");

        builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>(client => client.BaseAddress = address);
        builder.Services.AddHttpClient<IProductService, ApiProductService>(client => client.BaseAddress = address);
        builder.Services.AddHttpClient<IFileService, ApiFileService>(client => client.BaseAddress = address);
    }
}

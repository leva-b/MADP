using BSUIR_Leuchyshyn.UI.Models;
using BSUIR_Leuchyshyn.UI.Services.Authentication;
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

        builder.Services.Configure<KeycloakData>(builder.Configuration.GetSection("Keycloak"));
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddTransient<ApiBearerHandler>();
        builder.Services.AddHttpClient<ITokenAccessor, KeycloakTokenAccessor>(client => client.Timeout = TimeSpan.FromSeconds(10));
        builder.Services.AddHttpClient<IAuthService, KeycloakAuthService>(client => client.Timeout = TimeSpan.FromSeconds(30));

        builder.Services.AddHttpClient<ICategoryService, ApiCategoryService>(client => client.BaseAddress = address)
            .AddHttpMessageHandler<ApiBearerHandler>();
        builder.Services.AddHttpClient<IProductService, ApiProductService>(client => client.BaseAddress = address)
            .AddHttpMessageHandler<ApiBearerHandler>();
        builder.Services.AddHttpClient<IFileService, ApiFileService>(client => client.BaseAddress = address)
            .AddHttpMessageHandler<ApiBearerHandler>();
        builder.Services.AddHttpClient("avatar-api", client => client.BaseAddress = address);
    }
}

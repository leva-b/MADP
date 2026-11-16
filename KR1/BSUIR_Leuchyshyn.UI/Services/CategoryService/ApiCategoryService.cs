using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.Domain.Models;

namespace BSUIR_Leuchyshyn.UI.Services.CategoryService;

public class ApiCategoryService(HttpClient client) : ICategoryService
{
    public Task<ResponseData<List<Category>>> GetCategoryListAsync() =>
        ApiResponse.SendAsync<List<Category>>(client, new HttpRequestMessage(HttpMethod.Get, "Categories"));
}

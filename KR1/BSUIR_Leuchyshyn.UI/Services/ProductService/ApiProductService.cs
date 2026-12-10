using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.Domain.Models;
using BSUIR_Leuchyshyn.UI.Services.FileService;

namespace BSUIR_Leuchyshyn.UI.Services.ProductService;

public class ApiProductService(HttpClient client, IConfiguration configuration, IFileService files) : IProductService
{
    public Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
    {
        var route = "Dishes";
        if (!string.IsNullOrWhiteSpace(categoryNormalizedName))
            route += "/" + Uri.EscapeDataString(categoryNormalizedName);

        var pageSize = configuration.GetValue("ItemsPerPage", 3);
        route += $"?pageNo={pageNo}&pageSize={pageSize}";
        return ApiResponse.SendAsync<ListModel<Dish>>(client, new HttpRequestMessage(HttpMethod.Get, route));
    }

    public Task<ResponseData<Dish>> GetProductByIdAsync(int id) =>
        ApiResponse.SendAsync<Dish>(client, new HttpRequestMessage(HttpMethod.Get, $"Dishes/{id}"));

    public Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
    {
        product.Id = 0;
        product.Image = null;
        return SaveAsync(HttpMethod.Post, "Dishes", product, formFile);
    }

    public async Task<ResponseData<Dish>> UpdateProductAsync(int id, Dish product, IFormFile? formFile)
    {
        var current = await GetProductByIdAsync(id);
        if (!current.Successfull || current.Data is null)
            return current;

        product.Id = id;
        product.Image = current.Data.Image;
        product.MimeType = current.Data.MimeType;
        return await SaveAsync(HttpMethod.Put, $"Dishes/{id}", product, formFile);
    }

    public Task<ResponseData<bool>> DeleteProductAsync(int id) =>
        ApiResponse.SendAsync<bool>(client, new HttpRequestMessage(HttpMethod.Delete, $"Dishes/{id}"));

    private async Task<ResponseData<Dish>> SaveAsync(HttpMethod method, string route, Dish product, IFormFile? formFile)
    {
        string? uploadedImage = null;
        if (formFile is not null)
        {
            var upload = await files.SaveFileAsync(formFile);
            if (!upload.Successfull || string.IsNullOrEmpty(upload.Data))
                return ResponseData<Dish>.Error(upload.ErrorMessage ?? "Не удалось загрузить изображение.");

            uploadedImage = upload.Data;
            product.Image = uploadedImage;
            product.MimeType = formFile.ContentType;
        }

        product.Category = null;
        var result = await ApiResponse.SendAsync<Dish>(client, new HttpRequestMessage(method, route)
        {
            Content = JsonContent.Create(product)
        });

        if (!result.Successfull && uploadedImage is not null)
            await files.DeleteFileAsync(uploadedImage);

        return result;
    }
}

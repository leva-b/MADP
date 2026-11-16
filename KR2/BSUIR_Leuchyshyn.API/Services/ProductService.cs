using BSUIR_Leuchyshyn.API.Data;
using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BSUIR_Leuchyshyn.API.Services;

public class ProductService(AppDbContext context, ImageStore images) : IProductService
{
    private const int MaxPageSize = 20;

    public async Task<ResponseData<ListModel<Dish>>> GetProductListAsync(
        string? categoryNormalizedName, int pageNo = 1, int pageSize = 3)
    {
        if (pageNo < 1 || pageSize < 1)
            return ResponseData<ListModel<Dish>>.Error("Номер и размер страницы должны быть положительными.");

        pageSize = Math.Min(pageSize, MaxPageSize);
        var query = context.Dishes.AsNoTracking().Include(dish => dish.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(categoryNormalizedName))
            query = query.Where(dish => dish.Category!.NormalizedName == categoryNormalizedName);

        var count = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)pageSize));
        if (pageNo > totalPages)
            return ResponseData<ListModel<Dish>>.Error("Такой страницы не существует.");

        var dishes = await query.OrderBy(dish => dish.Id)
            .Skip((pageNo - 1) * pageSize).Take(pageSize).ToListAsync();
        foreach (var dish in dishes)
            SetPublicImage(dish);

        return ResponseData<ListModel<Dish>>.Success(new ListModel<Dish>
        {
            Items = dishes, CurrentPage = pageNo, TotalPages = totalPages
        });
    }

    public async Task<ResponseData<Dish>> GetProductByIdAsync(int id)
    {
        var dish = await context.Dishes.AsNoTracking().Include(dish => dish.Category)
            .FirstOrDefaultAsync(dish => dish.Id == id);
        if (dish is null)
            return ResponseData<Dish>.Error("Блюдо не найдено.");

        SetPublicImage(dish);
        return ResponseData<Dish>.Success(dish);
    }

    public async Task<ResponseData<Dish>> CreateProductAsync(Dish product)
    {
        var category = await context.Categories.FindAsync(product.CategoryId);
        if (category is null)
            return ResponseData<Dish>.Error("Категория не найдена.");
        if (!images.TryNormalize(product.Image, out var imagePath))
            return ResponseData<Dish>.Error("Файл изображения не найден.");

        var dish = new Dish { CategoryId = category.Id };
        Apply(dish, product, imagePath);
        context.Dishes.Add(dish);
        await context.SaveChangesAsync();
        return await GetProductByIdAsync(dish.Id);
    }

    public async Task<ResponseData<Dish>> UpdateProductAsync(int id, Dish product)
    {
        var dish = await context.Dishes.FindAsync(id);
        if (dish is null)
            return ResponseData<Dish>.Error("Блюдо не найдено.");
        if (!await context.Categories.AnyAsync(category => category.Id == product.CategoryId))
            return ResponseData<Dish>.Error("Категория не найдена.");
        if (!images.TryNormalize(product.Image, out var imagePath))
            return ResponseData<Dish>.Error("Файл изображения не найден.");

        var oldImage = dish.Image;
        Apply(dish, product, imagePath);
        await context.SaveChangesAsync();
        if (oldImage != imagePath)
            await images.DeleteUnusedAsync(oldImage);

        return await GetProductByIdAsync(id);
    }

    public async Task<ResponseData<bool>> DeleteProductAsync(int id)
    {
        var dish = await context.Dishes.FindAsync(id);
        if (dish is null)
            return ResponseData<bool>.Error("Блюдо не найдено.");

        var image = dish.Image;
        context.Dishes.Remove(dish);
        await context.SaveChangesAsync();
        await images.DeleteUnusedAsync(image);
        return ResponseData<bool>.Success(true);
    }

    private static void Apply(Dish target, Dish source, string? imagePath)
    {
        target.Name = source.Name.Trim();
        target.Description = source.Description.Trim();
        target.CategoryId = source.CategoryId;
        target.Price = decimal.Round(source.Price, 2);
        target.Image = imagePath;
        target.MimeType = ImageStore.MimeType(imagePath);
    }

    private void SetPublicImage(Dish dish)
    {
        dish.MimeType = ImageStore.MimeType(dish.Image ?? ImageStore.DefaultImage);
        dish.Image = images.PublicUrl(dish.Image);
    }
}

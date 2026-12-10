using BSUIR_Leuchyshyn.API.Data;
using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BSUIR_Leuchyshyn.API.Services;

public class CategoryService(AppDbContext context) : ICategoryService
{
    public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
    {
        var categories = await context.Categories.AsNoTracking().OrderBy(c => c.Id).ToListAsync();
        return ResponseData<List<Category>>.Success(categories);
    }
}

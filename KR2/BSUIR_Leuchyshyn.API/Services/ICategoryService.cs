using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.Domain.Models;

namespace BSUIR_Leuchyshyn.API.Services;

public interface ICategoryService
{
    Task<ResponseData<List<Category>>> GetCategoryListAsync();
}

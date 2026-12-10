using BSUIR_Leuchyshyn.API.Services;
using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Leuchyshyn.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryService service) : ControllerBase
{
    [HttpGet]
    public Task<ResponseData<List<Category>>> Get() => service.GetCategoryListAsync();
}

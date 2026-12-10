using Microsoft.AspNetCore.Authorization;
using BSUIR_Leuchyshyn.API.Services;
using BSUIR_Leuchyshyn.Domain.Entities;
using BSUIR_Leuchyshyn.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Leuchyshyn.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DishesController(IProductService service, IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    [HttpGet("{categoryNormalizedName}")]
    public async Task<ActionResult<ResponseData<ListModel<Dish>>>> GetList(
        [FromRoute] string? categoryNormalizedName, [FromQuery] string? category,
        [FromQuery(Name = "categoryNormalizedName")] string? categoryQuery, int pageNo = 1, int? pageSize = null)
    {
        var result = await service.GetProductListAsync(categoryNormalizedName ?? categoryQuery ?? category,
            pageNo, pageSize ?? configuration.GetValue("ItemsPerPage", 3));
        return result.Successfull ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ResponseData<Dish>>> GetById(int id)
    {
        var result = await service.GetProductByIdAsync(id);
        return result.Successfull ? Ok(result) : NotFound(result);
    }

    [Authorize(Policy = AuthPolicies.Admin)]
    [HttpPost]
    public async Task<ActionResult<ResponseData<Dish>>> Create(Dish product)
    {
        var result = await service.CreateProductAsync(product);
        if (!result.Successfull)
            return BadRequest(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result);
    }

    [Authorize(Policy = AuthPolicies.Admin)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ResponseData<Dish>>> Update(int id, Dish product)
    {
        if (product.Id != 0 && product.Id != id)
            return BadRequest(ResponseData<Dish>.Error("Идентификатор блюда не совпадает с адресом запроса."));
        var existing = await service.GetProductByIdAsync(id);
        if (!existing.Successfull)
            return NotFound(existing);

        var result = await service.UpdateProductAsync(id, product);
        return result.Successfull ? Ok(result) : BadRequest(result);
    }

    [Authorize(Policy = AuthPolicies.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ResponseData<bool>>> Delete(int id)
    {
        var result = await service.DeleteProductAsync(id);
        return result.Successfull ? Ok(result) : NotFound(result);
    }
}

using Microsoft.AspNetCore.Authorization;
using BSUIR_Leuchyshyn.API.Services;
using BSUIR_Leuchyshyn.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Leuchyshyn.API.Controllers;

[Authorize(Policy = AuthPolicies.Admin)]
[ApiController]
[Route("api/[controller]")]
public class FilesController(ImageStore images) : ControllerBase
{
    [HttpPost]
    [RequestSizeLimit(ImageStore.MaxFileSize + 65536)]
    public async Task<ActionResult<ResponseData<string>>> SaveFile([FromForm] IFormFile? file)
    {
        if (file is null)
            return BadRequest(ResponseData<string>.Error("Выберите изображение."));

        var result = await images.SaveFileAsync(file);
        return result.Successfull ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{fileName}")]
    public async Task<ActionResult<ResponseData<bool>>> DeleteFile(string fileName)
    {
        var result = await images.DeleteFileAsync(fileName);
        return result.Successfull ? Ok(result) : BadRequest(result);
    }
}

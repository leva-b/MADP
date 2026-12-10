using BSUIR_Leuchyshyn.API.Services;
using BSUIR_Leuchyshyn.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BSUIR_Leuchyshyn.API.Controllers;

[ApiController]
[Authorize(Policy = AuthPolicies.AvatarUpload)]
[Route("api/[controller]")]
public class AvatarsController(AvatarStore avatars) : ControllerBase
{
    [HttpPost]
    [RequestSizeLimit(ImageStore.MaxFileSize + 65536)]
    public async Task<ActionResult<ResponseData<string>>> Save([FromForm] IFormFile? file)
    {
        if (file is null)
            return BadRequest(ResponseData<string>.Error("Выберите изображение."));
        var result = await avatars.SaveAsync(file);
        return result.Successfull ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{name}")]
    public ActionResult<ResponseData<bool>> Delete(string name)
    {
        var result = avatars.Delete(name);
        return result.Successfull ? Ok(result) : BadRequest(result);
    }
}

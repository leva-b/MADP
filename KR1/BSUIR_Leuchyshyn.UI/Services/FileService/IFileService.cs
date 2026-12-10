using BSUIR_Leuchyshyn.Domain.Models;

namespace BSUIR_Leuchyshyn.UI.Services.FileService;

public interface IFileService
{
    Task<ResponseData<string>> SaveFileAsync(IFormFile formFile);
    Task<ResponseData<bool>> DeleteFileAsync(string fileUri);
}

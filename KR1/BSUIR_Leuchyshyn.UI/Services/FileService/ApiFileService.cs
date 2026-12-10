using System.Net.Http.Headers;
using BSUIR_Leuchyshyn.Domain.Models;

namespace BSUIR_Leuchyshyn.UI.Services.FileService;

public class ApiFileService(HttpClient client) : IFileService
{
    public Task<ResponseData<string>> SaveFileAsync(IFormFile formFile)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "Files");
        var multipart = new MultipartFormDataContent();
        var stream = new StreamContent(formFile.OpenReadStream());
        if (MediaTypeHeaderValue.TryParse(formFile.ContentType, out var contentType))
            stream.Headers.ContentType = contentType;
        multipart.Add(stream, "file", Path.GetFileName(formFile.FileName));
        request.Content = multipart;

        return ApiResponse.SendAsync<string>(client, request);
    }

    public Task<ResponseData<bool>> DeleteFileAsync(string fileUri)
    {
        var path = Uri.TryCreate(fileUri, UriKind.Absolute, out var uri) ? uri.AbsolutePath : fileUri;
        var name = Path.GetFileName(path);
        return ApiResponse.SendAsync<bool>(client,
            new HttpRequestMessage(HttpMethod.Delete, "Files/" + Uri.EscapeDataString(name)));
    }
}

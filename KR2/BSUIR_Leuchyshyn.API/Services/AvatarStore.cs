using System.Text.RegularExpressions;
using BSUIR_Leuchyshyn.Domain.Models;

namespace BSUIR_Leuchyshyn.API.Services;

public sealed class AvatarStore(IWebHostEnvironment environment, IConfiguration configuration)
{
    private readonly string _directory = Path.Combine(environment.WebRootPath, "images", "avatars");
    private readonly Uri _publicUrl = new(configuration["PublicUrl"] ?? "http://localhost:5002");

    public async Task<ResponseData<string>> SaveAsync(IFormFile file)
    {
        if (file.Length == 0 || file.Length > ImageStore.MaxFileSize)
            return ResponseData<string>.Error("Размер аватара должен быть от 1 байта до 5 МБ.");

        await using var source = file.OpenReadStream();
        var header = new byte[12];
        var length = await source.ReadAtLeastAsync(header, header.Length, false);
        var extension = ImageStore.DetectExtension(header, length);
        if (extension is null)
            return ResponseData<string>.Error("Разрешены изображения JPEG, PNG и WebP.");

        Directory.CreateDirectory(_directory);
        var name = Guid.NewGuid().ToString("N") + extension;
        var path = Path.Combine(_directory, name);
        try
        {
            await using var target = new FileStream(path, FileMode.CreateNew);
            await target.WriteAsync(header.AsMemory(0, length));
            await source.CopyToAsync(target);
        }
        catch
        {
            File.Delete(path);
            throw;
        }

        return ResponseData<string>.Success(new Uri(_publicUrl, "/images/avatars/" + name).AbsoluteUri);
    }

    public ResponseData<bool> Delete(string name)
    {
        if (!Regex.IsMatch(name, @"\A[0-9a-f]{32}\.(png|jpg|webp)\z"))
            return ResponseData<bool>.Error("Некорректное имя файла.");
        File.Delete(Path.Combine(_directory, name));
        return ResponseData<bool>.Success(true);
    }
}

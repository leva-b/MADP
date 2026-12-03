using System.Text.RegularExpressions;
using BSUIR_Leuchyshyn.API.Data;
using BSUIR_Leuchyshyn.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace BSUIR_Leuchyshyn.API.Services;

public class ImageStore
{
    public const string DefaultImage = "/images/seed/noimage.png";
    public const long MaxFileSize = 5 * 1024 * 1024;
    private const string UploadPrefix = "/images/uploads/";
    private readonly string _uploadsDirectory;
    private readonly string _seedDirectory;
    private readonly Uri _publicUrl;
    private readonly AppDbContext _context;
    private readonly ILogger<ImageStore> _logger;

    public ImageStore(IWebHostEnvironment environment, IConfiguration configuration,
        AppDbContext context, ILogger<ImageStore> logger)
    {
        _uploadsDirectory = Path.Combine(environment.WebRootPath, "images", "uploads");
        _seedDirectory = Path.Combine(environment.WebRootPath, "images", "seed");
        _publicUrl = new Uri(configuration["PublicUrl"] ?? "http://localhost:5002");
        _context = context;
        _logger = logger;
        Directory.CreateDirectory(_uploadsDirectory);
    }

    public string PublicUrl(string? path) => new Uri(_publicUrl, path ?? DefaultImage).AbsoluteUri;

    public static string? MimeType(string? path) => Path.GetExtension(path)?.ToLowerInvariant() switch
    {
        ".png" => "image/png",
        ".jpg" => "image/jpeg",
        ".jpeg" => "image/jpeg",
        ".webp" => "image/webp",
        _ => null
    };

    public string? CopySeedImage(string fileName)
    {
        var source = Path.Combine(_seedDirectory, fileName);
        if (!File.Exists(source))
            return null;

        var name = Guid.NewGuid().ToString("N") + Path.GetExtension(fileName);
        File.Copy(source, Path.Combine(_uploadsDirectory, name));
        return UploadPrefix + name;
    }

    public bool TryNormalize(string? image, out string? path)
    {
        path = null;
        if (string.IsNullOrWhiteSpace(image))
            return true;

        var candidate = image;
        if (!candidate.StartsWith('/'))
        {
            if (!Uri.TryCreate(candidate, UriKind.Absolute, out var url) ||
                (url.Scheme != "http" && url.Scheme != "https"))
                return false;
            candidate = url.AbsolutePath;
        }
        if (candidate == DefaultImage)
            return true;

        if (!TryGetUploadName(candidate, out var name) ||
            !File.Exists(Path.Combine(_uploadsDirectory, name)))
            return false;

        path = UploadPrefix + name;
        return true;
    }

    public async Task<ResponseData<string>> SaveFileAsync(IFormFile file)
    {
        if (file.Length == 0 || file.Length > MaxFileSize)
            return ResponseData<string>.Error("Размер изображения должен быть не более 5 МБ.");

        await using var source = file.OpenReadStream();
        var header = new byte[12];
        var length = await source.ReadAtLeastAsync(header, header.Length, false);
        var extension = DetectExtension(header, length);
        if (extension is null)
            return ResponseData<string>.Error("Разрешены изображения JPEG, PNG и WebP.");

        var name = Guid.NewGuid().ToString("N") + extension;
        var path = Path.Combine(_uploadsDirectory, name);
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

        return ResponseData<string>.Success(PublicUrl(UploadPrefix + name));
    }

    public async Task<ResponseData<bool>> DeleteUnusedAsync(string? path)
    {
        if (path is null || !TryGetUploadName(path, out var name))
            return ResponseData<bool>.Success(true);

        if (await _context.Dishes.AnyAsync(dish => dish.Image == path))
            return ResponseData<bool>.Error("Изображение используется блюдом.");

        try
        {
            File.Delete(Path.Combine(_uploadsDirectory, name));
            return ResponseData<bool>.Success(true);
        }
        catch (IOException ex)
        {
            _logger.LogWarning(ex, "Не удалось удалить файл {Name}", name);
            return ResponseData<bool>.Error("Не удалось удалить изображение.");
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Не удалось удалить файл {Name}", name);
            return ResponseData<bool>.Error("Не удалось удалить изображение.");
        }
    }

    public Task<ResponseData<bool>> DeleteFileAsync(string fileName)
    {
        var path = UploadPrefix + fileName;
        return TryGetUploadName(path, out _)
            ? DeleteUnusedAsync(path)
            : Task.FromResult(ResponseData<bool>.Error("Некорректное имя файла."));
    }

    private static bool TryGetUploadName(string path, out string name)
    {
        name = path.StartsWith(UploadPrefix, StringComparison.Ordinal)
            ? path[UploadPrefix.Length..] : string.Empty;

        return Regex.IsMatch(name, @"\A[0-9a-f]{32}\.(png|jpg|jpeg|webp)\z");
    }

    internal static string? DetectExtension(byte[] header, int length)
    {
        if (length >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
            return ".png";
        if (length >= 3 && header[0] == 255 && header[1] == 216 && header[2] == 255)
            return ".jpg";
        if (length >= 12 && header.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
            header.AsSpan(8, 4).SequenceEqual("WEBP"u8))
            return ".webp";
        return null;
    }
}

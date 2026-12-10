using BSUIR_Leuchyshyn.API.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Xunit;

namespace BSUIR_Leuchyshyn.Tests;

public class AvatarStoreTests
{
    [Fact]
    public async Task UploadUsesRandomNameAndRejectsNonImages()
    {
        var root = Path.Combine(Path.GetTempPath(), "avatar-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var store = new AvatarStore(new TestEnvironment { WebRootPath = root },
                new ConfigurationBuilder().AddInMemoryCollection().Build());

            // One-pixel PNG.
            using var png = new MemoryStream(Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+X8ZsAAAAASUVORK5CYII="));
            var file = new FormFile(png, 0, png.Length, "file", "original.png");
            var saved = await store.SaveAsync(file);
            Assert.True(saved.Successfull);
            var url = new Uri(saved.Data!);
            var name = Path.GetFileName(url.AbsolutePath);
            Assert.Matches("^[0-9a-f]{32}[.]png$", name);
            Assert.True(File.Exists(Path.Combine(root, "images", "avatars", name)));
            Assert.False(store.Delete("../original.png").Successfull);
            Assert.True(store.Delete(name).Successfull);

            using var invalid = new MemoryStream("not an image"u8.ToArray());
            var bad = await store.SaveAsync(new FormFile(invalid, 0, invalid.Length, "file", "pretend.png"));
            Assert.False(bad.Successfull);
        }
        finally
        {
            // The unique directory belongs only to this test.
            Directory.Delete(root, true);
        }
    }

    private sealed class TestEnvironment : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } = "";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ApplicationName { get; set; } = "Tests";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = "";
        public string EnvironmentName { get; set; } = "Development";
    }
}

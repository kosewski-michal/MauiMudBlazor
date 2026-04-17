using MauiMudBlazor.Features.Map.Helpers;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapPhotoUrlHelperTests
{
    [Fact]
    public void ForDisplay_ReturnsHttpUrls()
    {
        const string url = "https://example.com/photo.jpg";
        Assert.Equal(url, MapPhotoUrlHelper.ForDisplay(url));
    }

    [Fact]
    public void ForDisplay_ReturnsNull_ForRelativePaths()
    {
        Assert.Null(MapPhotoUrlHelper.ForDisplay("./data/zdjecia/test.jpg"));
    }

    [Fact]
    public void NormalizePhotoUrl_ConvertsRelativePath_WhenFileExists()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        var photoPath = Path.Combine(tempDir, "zdjecia", "test.jpg");
        Directory.CreateDirectory(Path.GetDirectoryName(photoPath)!);
        File.WriteAllText(photoPath, "fake");

        try
        {
            var result = MapPhotoUrlHelper.NormalizePhotoUrl("./data/zdjecia/test.jpg", tempDir);
            Assert.NotNull(result);
            Assert.StartsWith("file://", result, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void NormalizePhotoUrl_ReturnsNull_WhenFileMissing()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            Assert.Null(MapPhotoUrlHelper.NormalizePhotoUrl("./data/zdjecia/missing.jpg", tempDir));
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }
}

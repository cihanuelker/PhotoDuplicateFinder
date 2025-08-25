namespace PhotoDuplicateFinder.Core.Models;

public class ImageInfo
{
    public string Path { get; set; } = string.Empty;
    public long FileSize { get; set; }

    public string? FileHash { get; set; }
    public string? PerceptualHash { get; set; }
}

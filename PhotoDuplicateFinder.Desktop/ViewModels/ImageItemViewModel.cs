using System.Windows.Media.Imaging;

namespace PhotoDuplicateFinder.Desktop.ViewModels;

public class ImageItemViewModel(string path, long fileSize, BitmapImage? thumbnail)
{
    public string Path { get; } = path;
    public long FileSize { get; } = fileSize;
    public BitmapImage? Thumbnail { get; } = thumbnail;
}

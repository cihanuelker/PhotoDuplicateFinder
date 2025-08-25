using PhotoDuplicateFinder.Core.Interfaces;
using PhotoDuplicateFinder.Core.Models;

namespace PhotoDuplicateFinder.Core.Services;

public class FileScanner  : IFileScanner
{
    private static readonly string[] _imageExtensions = [".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff"];

    public List<ImageInfo> Scan(string directoryPath)
    {
        var result = new List<ImageInfo>();

        if (!Directory.Exists(directoryPath))
            return result;

        var files = Directory.EnumerateFiles(directoryPath, "*.*", SearchOption.AllDirectories)
            .Where(f => _imageExtensions.Contains(Path.GetExtension(f).ToLower()));

        foreach (var file in files)
        {
            var fileInfo = new FileInfo(file);
            result.Add(new ImageInfo
            {
                Path = file,
                FileSize = fileInfo.Length
            });
        }

        return result;
    }
}

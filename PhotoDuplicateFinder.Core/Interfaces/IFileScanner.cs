using PhotoDuplicateFinder.Core.Models;

namespace PhotoDuplicateFinder.Core.Interfaces;

public interface IFileScanner
{
    List<ImageInfo> Scan(string directoryPath);
}

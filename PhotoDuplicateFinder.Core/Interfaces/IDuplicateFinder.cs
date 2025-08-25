using PhotoDuplicateFinder.Core.Models;

namespace PhotoDuplicateFinder.Core.Interfaces;

public interface IDuplicateFinder
{
    List<DuplicateGroup> FindExactDuplicates(List<ImageInfo> images);
    List<DuplicateGroup> FindSimilarDuplicates(List<ImageInfo> images, int tolerance = 5);
}

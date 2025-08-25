using PhotoDuplicateFinder.Core.Interfaces;
using PhotoDuplicateFinder.Core.Models;

namespace PhotoDuplicateFinder.Core.Services;

public class DuplicateFinder(IImageHasher hasher) : IDuplicateFinder
{
    private readonly IImageHasher _hasher = hasher;

    public List<DuplicateGroup> FindExactDuplicates(List<ImageInfo> images)
    {
        return [.. images
            .Where(img => img.FileHash != null)
            .GroupBy(img => img.FileHash)
            .Where(g => g.Count() > 1)
            .Select(g => new DuplicateGroup { Images = [.. g] })];
    }

    public List<DuplicateGroup> FindSimilarDuplicates(List<ImageInfo> images, int tolerance = 5)
    {
        var result = new List<DuplicateGroup>();
        var used = new HashSet<ImageInfo>();

        foreach (var img in images)
        {
            if (img.PerceptualHash == null || used.Contains(img)) continue;

            var group = new DuplicateGroup { Images = [img] };

            foreach (var other in images)
            {
                if (other == img || other.PerceptualHash == null || used.Contains(other)) continue;

                var distance = _hasher.ComputeHammingDistance(img.PerceptualHash, other.PerceptualHash);
                if (distance <= tolerance)
                {
                    group.Images.Add(other);
                    used.Add(other);
                }
            }

            if (group.Images.Count > 1)
            {
                result.Add(group);
                foreach (var gImg in group.Images) used.Add(gImg);
            }
        }

        return result;
    }
}

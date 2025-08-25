namespace PhotoDuplicateFinder.Core.Interfaces;

public interface IImageHasher
{
    string ComputeFileHash(string filePath);
    string ComputePerceptualHash(string filePath);
    int ComputeHammingDistance(string hex1, string hex2);
}

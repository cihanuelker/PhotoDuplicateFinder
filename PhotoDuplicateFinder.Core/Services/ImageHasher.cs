using PhotoDuplicateFinder.Core.Interfaces;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Security.Cryptography;

namespace PhotoDuplicateFinder.Core.Services;

public class ImageHasher :IImageHasher
{
    public string ComputeFileHash(string filePath)
    {
        using var md5 = MD5.Create();
        using var stream = File.OpenRead(filePath);
        var hashBytes = md5.ComputeHash(stream);
        return ConvertToHex(hashBytes);
    }

    public string ComputePerceptualHash(string filePath)
    {
        using Image<Rgba32> image = Image.Load<Rgba32>(filePath);
        image.Mutate(ctx => ctx.Resize(new Size(8, 8)).Grayscale());

        var pixels = new byte[64];
        int i = 0;
        for (int y = 0; y < 8; y++)
            for (int x = 0; x < 8; x++)
                pixels[i++] = image[x, y].R;

        double avg = pixels.Average(b => (double)b);

        ulong mask = 0UL;

        for (int bit = 0; bit < 64; bit++)
            if (pixels[bit] >= avg) mask |= 1UL << bit;

        return mask.ToString("X16");
    }

    public int ComputeHammingDistance(string hex1, string hex2)
    {
        ulong h1 = Convert.ToUInt64(hex1, 16);
        ulong h2 = Convert.ToUInt64(hex2, 16);
        ulong diff = h1 ^ h2;

        int count = 0;
        while (diff != 0) 
        { 
            diff &= diff - 1; 
            count++; 
        }
        return count;
    }

    private static string ConvertToHex(byte[] bytes)
        => BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
}

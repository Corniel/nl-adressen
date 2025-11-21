using System.IO.Compression;

namespace BagExtractParser;

public static class Program
{
    public static void Main(params string[] args)
    {
        var extract = BagExtract.ReadFromZip(@"C:\Users\Wesley\Downloads\lvbag-extract-nl.zip");

        using var fs = File.Create("output.brotli");
        using var compressor = new BrotliStream(fs, CompressionLevel.SmallestSize, true);
        extract.Write(compressor);

        compressor.Flush();
        fs.Flush();
    }
}
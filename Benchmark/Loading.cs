using BenchmarkDotNet.Attributes;
using System.IO;
using Nederland.Adressen;
using Nederland.Adressen.IO;

namespace Benchmark;

public class Loading
{
    private readonly Stream Stream;
    private readonly AdressenReader Reader;

    public Loading()
    {
        Stream = typeof(Adressen).Assembly.GetManifestResourceStream("Nederland.Adressen.data.bin") ?? Stream.Null;
        Reader = AdressenReader.FromBrotli(Stream);
    }

    [Benchmark]
    public Adressen Text()
    {
        Stream.Position = 0;
        return Reader.ReadAdressen();
    }
}

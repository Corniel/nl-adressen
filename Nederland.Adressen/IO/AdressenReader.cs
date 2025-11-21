using System.Data;
using System.IO;
using System.IO.Compression;

namespace Nederland.Adressen.IO;

public sealed class AdressenReader(Stream stream) : StreamReader(stream)
{
    [Impure]
    public Adressen ReadAdressen()
    {
        var adressen = new Adressen();

        Provincie provincie = null!;
        Plaats plaats = null!;
        Straat straat = null!;
        Postcode postcode = null!;

        while (ReadLine() is { } line)
        {
            if (line[0] is Header.Provincie)
                provincie = adressen.Provincie(line[1..]);
            else if (line[0] is Header.Plaats)
                plaats = provincie.Plaats(line[1..]);
            else if (line[0] is Header.Straat)
                straat = plaats.Straat(line[1..]);
            else
            {
                var parts = line.Split(Splitters);
                var code = parts[0];
                if (code.Length < 6)
                {
                    code = postcode.Code.ToString()[..(6 - code.Length)] + code;
                }
                postcode = straat.Postcode(PostalCode.Parse(code));

                foreach (var entry in parts.Skip(1)
                    .SelectMany(x => AdresRange.Parse(x))
                    .OrderBy(e => e.Nummer)
                    .ThenBy(e => e.Toevoeging))
                    postcode.Adres(entry);
            }
        }
        return adressen;
    }

    private static readonly char[] Splitters = [':', ','];

    [Impure]
    public static AdressenReader FromGZip(Stream stream)
        => new(new GZipStream(stream, CompressionMode.Decompress));

    [Impure]
    public static AdressenReader FromBrotli(Stream stream)
       => new(new BrotliStream(stream, CompressionMode.Decompress));
}

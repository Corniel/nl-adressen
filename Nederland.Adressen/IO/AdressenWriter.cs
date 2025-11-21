using System.IO;
using System.IO.Compression;

namespace Nederland.Adressen.IO;

public sealed class AdressenWriter(Stream stream) : StreamWriter(stream)
{
    public void Write(Adressen adressen)
    {
        foreach (var provincie in adressen.Provincies.OrderBy(p => p.Naam))
            Write(provincie);
    }

    private void Write(Provincie provincie)
    {
        Write(Header.Provincie);
        Write(provincie.Naam);
        Line();

        foreach (var plaats in provincie.Plaatsen.OrderBy(x => x.Naam))
            Write(plaats);
    }

    private void Write(Plaats plaats)
    {
        Write(Header.Plaats);
        Write(plaats.Naam);
        Line();

        foreach (var straat in plaats.Straten.OrderBy(x => x.Naam))
            Write(straat);
    }

    private void Write(Straat straat)
    {
        Write(Header.Straat);
        Write(straat.Naam);
        Line();
        Write(straat.Postcodes);
    }

    private void Write(IReadOnlyCollection<Postcode> postcodes)
    {
        var prev = PostalCode.Empty;

        foreach (var postcode in postcodes.OrderBy(x => x.Code))
        {
            prev = Postcode(postcode.Code, prev);

            var ranges = postcode.Adressen
                .OrderBy(a => a.Toevoeging is not { Length: 0 })
                .ThenBy(a => a.Huisnummer)
                .ThenBy(a => a.Toevoeging)
                .Select(a => new AdresRange(a.Huisnummer, a.Toevoeging))
                .ToList();

            for (var i = 1; i < ranges.Count; i++)
            {
                if (ranges[i - 1].Merge(ranges[i]) is { } merge)
                {
                    ranges[i - 1] = AdresRange.Empty;
                    ranges[i - 0] = merge;
                }
            }
            Write(string.Join(',', ranges.Where(r => r.HasValue)));
            Line();
        }

        PostalCode Postcode(PostalCode curr, PostalCode prev)
        {
            var prv = prev.ToString().AsSpan();
            var cur = curr.ToString().AsSpan();

            while (prv.Length is not 0 && cur.Length is not 0 && prv[0] == cur[0])
            {
                prv = prv[1..];
                cur = cur[1..];
            }
            Write(cur.ToString());
            Write(':');

            return curr;
        }
    }

    private void Line() => Write('\n');

    [Impure]
    public static AdressenWriter ToBrotli(Stream stream)
        => new(new BrotliStream(stream, new BrotliCompressionOptions { Quality = 11 }));

    [Impure]
    public static AdressenWriter ToGZip(Stream stream)
        => new(new GZipStream(stream, new ZLibCompressionOptions { CompressionLevel = 9 }));
}

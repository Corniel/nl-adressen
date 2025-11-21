using CsvHelper;
using CsvHelper.Configuration.Attributes;
using System.IO;
using System.Net.Http;
using System.Reflection;
using Nederland.Adressen;
using Nederland.Adressen.IO;

namespace Specs.IO.Generate_specs;

[Explicit]
public class Data
{
    private static Adressen Create()
        => (Adressen)typeof(Adressen).GetConstructor(BindingFlags.DoNotWrapExceptions - 1, [])!.Invoke([]);

    [Test]
    public async Task Generate()
    {
        using var load = await Load();

        using var reader = new StreamReader(load);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        var adressen = Create();

        foreach (var record in csv.EnumerateRecords<Record>(new()))
        {
            var provincie = adressen.Provincie(record.Provincie.Trim());
            var plaats = provincie.Plaats(Plaatsnaam(record.Woonplaats));
            var straat = plaats.Straat(record.Straat.Trim());
            var code = straat.Postcode(PostalCode.Parse(record.Postcode));
            _ = code.Adres(record.Huisnummer.Trim());
        }

        using var data_br = new FileStream("../../../../Nederland.Adressen/data.br", FileMode.Create, FileAccess.Write);
        using var br_writer = AdressenWriter.ToBrotli(data_br);
        br_writer.Write(adressen);

        //using var data_zip = new FileStream("../../../../Nederland.Adressen/data.zip", FileMode.Create, FileAccess.Write);
        //using var zip_writer = AdressenWriter.ToGzip(data_zip);
        //zip_writer.Write(adressen);

        static string Plaatsnaam(string plaats)
        {
            var plaatsnaam = plaats.Trim();
            var space = plaatsnaam.LastIndexOf(' ');

            if (space > 0)
            {
                var end = plaatsnaam[(space + 1)..];

                if (end[0] is '(' ||
                    end.All(char.IsUpper) ||
                    end is "Gld")
                {
                    plaatsnaam = plaatsnaam[..space];
                }
            }
            return plaatsnaam;
        }
    }

    private static async Task<Stream> Load()
    {
        var file = new FileInfo("../../../Data/adressen.csv");

        if (file.Exists)
        {
            return file.OpenRead();
        }
        using var client = new HttpClient();

        using var tar_xz = new FileStream("../../../Data/adressen.tar.xz", FileMode.Create, FileAccess.Write);
        using var response = await client.GetAsync("https://github.com/LJPc-solutions/Nederlandse-adressen-en-postcodes/raw/refs/heads/main/adressen.tar.xz");
        using var download = response.Content.ReadAsStream();

        await download.CopyToAsync(tar_xz);

        tar_xz.Flush();

        throw new InvalidCastException("Can not read the archive. Decompress is manually.");


        //using var factory = ArchiveFactory.Open(stream);

        //return new XZStream(stream);
    }

    private sealed record Record
    {
        [Name("postcode")]
        public string Postcode { get; set; } = string.Empty;

        [Name("huisnummer")]
        public string Huisnummer { get; set; } = string.Empty;

        [Name("straat")]
        public string Straat { get; set; } = string.Empty;

        [Name("woonplaats")]
        public string Woonplaats { get; set; } = string.Empty;

        [Name("provincie")]
        public string Provincie { get; set; } = string.Empty;
    }
}

internal static class WriterExtensions
{
    extension(StreamWriter w)
    {
        public StreamWriter Add(char c) { w.Write(c); return w; }
        public StreamWriter Add(object o) { w.Write(o); return w; }
        public void NewLine() => w.Write('\n');
    }
}

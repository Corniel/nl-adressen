using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace BagExtractParser;

public sealed partial class BagExtract
{
    private readonly BagExtractWoonplaats[] woonplaatsen;
    private readonly BagExtractStraat[] straten;
    private readonly BagExtractAdres[] adressen;

    private static readonly Regex innerZipRegex = InnerZipRegex();

    [GeneratedRegex(@"\d{4}(\w+)\d{8}")]
    private static partial Regex InnerZipRegex();

    private BagExtract(
        BagExtractWoonplaats[] woonplaatsen,
        BagExtractStraat[] straten,
        BagExtractAdres[] adressen)
    {
        this.woonplaatsen = woonplaatsen;
        this.straten = straten;
        this.adressen = adressen;
    }

    public static BagExtract ReadFromZip(string zipFile)
    {
        var woonplaatsIdToIndex = new Dictionary<string, int>();
        var woonplaatsen = new List<BagExtractWoonplaats>();
        var straatIdToIndex = new Dictionary<string, int>();
        var straten = new List<BagExtractStraat>();
        var adresIdToIndex = new Dictionary<string, int>();
        var adressen = new List<BagExtractAdres>();

        void AddOrUpdate<TKey, TValue>(
            Dictionary<TKey, int> dict,
            List<TValue> list,
            TKey id,
            TValue entry)
            where TKey : notnull
        {
            if (dict.TryGetValue(id, out var oldIndex))
            {
                list[oldIndex] = entry;
            }
            else
            {
                dict[id] = list.Count;
                list.Add(entry);
            }
        }

        using var rootZip = ZipFile.OpenRead(zipFile);
        ParseEntry(rootZip, "WPL", (ns, obj) =>
        {
            var wpl = obj.Element(ns, "Woonplaats");
            var id = wpl.Element(ns, "identificatie").Value;
            var naam = wpl.Element(ns, "naam").Value;

            AddOrUpdate(
                woonplaatsIdToIndex,
                woonplaatsen,
                id,
                new BagExtractWoonplaats
                {
                    Naam = naam,
                });
        });

        ParseEntry(rootZip, "OPR", (ns, obj) =>
        {
            var opr = obj.Element(ns, "OpenbareRuimte");
            var id = opr.Element(ns, "identificatie").Value;
            var naam = opr.Element(ns, "naam").Value;

            var ligtIn = opr.Element(ns, "ligtIn");
            var objectenRefNamespace = ligtIn.GetNamespaceOfPrefix("Objecten-ref");
            var woonplaatsId = ligtIn.Element(objectenRefNamespace, "WoonplaatsRef").Value;
            var woonplaatsIndex = woonplaatsIdToIndex[woonplaatsId];

            AddOrUpdate(
                straatIdToIndex,
                straten,
                id,
                new BagExtractStraat
                {
                    Naam = naam,
                    Woonplaats = woonplaatsIndex,
                });
        });

        ParseEntry(rootZip, "NUM", (ns, obj) =>
        {
            var num = obj.Element(ns, "Nummeraanduiding");
            var id = num.Element(ns, "identificatie").Value;
            var huisnummer = int.Parse(num.Element(ns, "huisnummer").Value);
            var huisletter = num.Element(ns, "huisletter")?.Value;
            var huisnummerToevoeging = num.Element(ns, "huisnummertoevoeging")?.Value;
            var postcode = num.Element(ns, "postcode")?.Value;

            var ligtAan = num.Element(ns, "ligtAan");
            var objectenRefNamespace = ligtAan.GetNamespaceOfPrefix("Objecten-ref");
            var straatId = ligtAan.Element(objectenRefNamespace, "OpenbareRuimteRef").Value;
            var straatIndex = straatIdToIndex[straatId];

            AddOrUpdate(
                adresIdToIndex,
                adressen,
                id,
                new BagExtractAdres
                {
                    Huisnummer = huisnummer,
                    HuisLetter = huisletter,
                    HuisnummerToevoeging = huisnummerToevoeging,
                    Postcode = postcode,
                    Straat = straatIndex,
                });
        });

        return new(woonplaatsen.ToArray(), straten.ToArray(), adressen.ToArray());
    }

    public void Write(Stream stream)
    {
        using var writer = new StreamWriter(stream);

        writer.Write(woonplaatsen.Length);
        foreach (var item in woonplaatsen)
        {
            writer.WriteStringWithLength(item.Naam);
        }

        writer.Write(straten.Length);
        foreach (var item in straten)
        {
            writer.WriteStringWithLength(item.Naam);
            writer.Write(item.Woonplaats);
        }

        writer.Write(adressen.Length);
        foreach (var item in adressen)
        {
            writer.Write(item.Straat);
            writer.Write(item.Huisnummer);
            writer.WriteStringWithLength(item.HuisLetter);
            writer.WriteStringWithLength(item.HuisnummerToevoeging);
            writer.WriteStringWithLength(item.Postcode);
        }

        writer.Flush();
    }

    private static void ParseDocument(ZipArchive zip, string doc, Action<XDocument> handle)
    {
        foreach (var entry in zip.Entries)
        {
            if (innerZipRegex.Match(entry.Name) is not { Success: true } match || match.Groups[1].Value != doc)
            {
                continue;
            }

            using var innerZipStream = entry.Open();
            using var innerZip = new ZipArchive(innerZipStream, ZipArchiveMode.Read);

            var i = 0;
            foreach (var innerEntry in innerZip.Entries)
            {
                i++;

                using var innerEntryStream = innerEntry.Open();
                var content = XDocument.Load(innerEntryStream);

                Console.WriteLine($"Parsing {doc} {i}/{innerZip.Entries.Count}...");
                handle(content);
                Console.WriteLine($"Finished parsing {doc} {i}/{innerZip.Entries.Count}.");
            }
        }
    }

    private static void ParseEntry(ZipArchive zip, string doc, Action<XNamespace, XElement> handle)
        => ParseDocument(zip, doc, xml =>
        {
            var bagStand = xml.Root;

            var slNamespace = bagStand.GetNamespaceOfPrefix("sl");
            var slBagExtractNamespace = bagStand.GetNamespaceOfPrefix("sl-bag-extract");
            var objectenNamespace = bagStand.GetNamespaceOfPrefix("Objecten");

            var standBestand = bagStand.Element(slNamespace, "standBestand");
            var standen = standBestand.Elements(slNamespace, "stand");

            foreach (var stand in standen)
            {
                var bagObject = stand.Element(slBagExtractNamespace, "bagObject");

                handle(objectenNamespace, bagObject);
            }
        });
}

public readonly record struct BagExtractStraat
{
    public required string Naam { get; init; }

    public required int Woonplaats { get; init; }
}

public readonly record struct BagExtractWoonplaats
{
    public required string Naam { get; init; }
}

public readonly record struct BagExtractAdres
{
    public required int Huisnummer { get; init; }

    public required string? HuisLetter { get; init; }

    public required string? HuisnummerToevoeging { get; init; }

    public required string? Postcode { get; init; }

    public required int Straat { get; init; }
}

file static class Extensions
{
    public static XElement? Element(this XElement element, XNamespace @namespace, string name)
        => element.Element(@namespace + name);

    public static IEnumerable<XElement> Elements(this XElement element, XNamespace @namespace, string name)
        => element.Elements(@namespace + name);

    public static void WriteStringWithLength(this StreamWriter writer, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            writer.Write(0);
            return;
        }

        var bytes = Encoding.UTF8.GetBytes(value);
        writer.Write(bytes.Length);
        writer.Write(bytes);
    }
}
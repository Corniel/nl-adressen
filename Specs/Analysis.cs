using Qowaiv.Formatting;
using Nederland.Adressen;

namespace Specs.Analysis;

public class Adresggegevens
{
    [Test]
    public void Totaal()
    {
        var nl = Adressen.Nederland;
        var totaal = nl.Plaatsen
            .SelectMany(p => p.Straten)
            .SelectMany(s => s.Postcodes)
            .Sum(p => p.Adressen.Count);

        totaal.Should().Be(9_680_609);
    }

    [Test]
    public void Huisnummer()
    {
        var nl = Adressen.Nederland;
        var maximum = nl.Plaatsen
            .SelectMany(p => p.Straten)
            .SelectMany(s => s.Postcodes)
            .SelectMany(p => p.Adressen)
            .OrderByDescending(a => a.Huisnummer)
            .First();

        maximum.Should().BeEquivalentTo(new
        {
            Postcode = new { Straat = new { Naam = "Sportlaan", Plaats = new { Naam = "Egmond aan Zee" } } },
            Huisnummer = HouseNumber.Create(99999),
        });
    }

    [Test]
    public void Toevoegingen()
    {
        var lookup = new Dictionary<char, int>();

        var nl = Adressen.Nederland;
        foreach (var ch in nl.Plaatsen
            .SelectMany(p => p.Straten)
            .SelectMany(s => s.Postcodes)
            .SelectMany(p => p.Adressen)
            .SelectMany(a => a.Toevoeging))
        {
            if (!lookup.TryAdd(ch, 1))
            {
                lookup[ch]++;
            }
        }
        foreach (var kvp in lookup.OrderByDescending(kvp => kvp.Value))
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }

        lookup.Should().NotContainKey('/', because: "Gebruikt voor ranges")
            .And.NotContainKey('=', because: "Gebruikt voor ranges");
    }

    [Test]
    public void Straatnamen()
    {
        var lookup = new Dictionary<string, int>();

        var nl = Adressen.Nederland;
        foreach (var naam in nl.Plaatsen
            .SelectMany(p => p.Straten)
            .Select(s => s.Naam))
        {
            if (!lookup.TryAdd(naam, 1))
            {
                lookup[naam]++;
            }
        }
        foreach (var kvp in lookup.Where(kvp => kvp.Value > 1).OrderByDescending(kvp => kvp.Value))
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }
    }
}

public class Plaatsen
{
    [Test]
    public void Sommige_komen_meerdere_keren_voor()
    {
        var nl = Adressen.Nederland;
        var occurences = new Dictionary<string, int>();

        foreach (var plaats in nl.Plaatsen)
        {
            if (!occurences.TryAdd(plaats.Naam, 1))
            {
                occurences[plaats.Naam]++;
            }
        }

        var multiple = occurences.Where(kvp => kvp.Value > 1)
            .OrderByDescending(kvp => kvp.Value)
            .ThenBy(kvp => kvp.Key);

        foreach (var kvp in multiple)
            Console.WriteLine($"{{ \"{kvp.Key}\", {kvp.Value} }},");

        multiple.Should().BeEquivalentTo(new Dictionary<string, int>
        {
            { "Rijswijk", 3 },
            { "Achterveld", 2 },
            { "Afferden", 2 },
            { "Alphen", 2 },
            { "Alteveer", 2 },
            { "Baarlo", 2 },
            { "Beek", 2 },
            { "Bergen", 2 },
            { "Beuningen", 2 },
            { "Broekhuizen", 2 },
            { "Buren", 2 },
            { "Den Ham", 2 },
            { "Den Hoorn", 2 },
            { "Echten", 2 },
            { "Elsloo", 2 },
            { "Geesteren", 2 },
            { "Hengelo", 2 },
            { "Hoorn", 2 },
            { "Huis ter Heide", 2 },
            { "Katwijk", 2 },
            { "Laren", 2 },
            { "Noordeinde", 2 },
            { "Noordwijk", 2 },
            { "Noordwolde", 2 },
            { "Oosterend", 2 },
            { "Oosterhout", 2 },
            { "Oosterwolde", 2 },
            { "Oudemolen", 2 },
            { "Rossum", 2 },
            { "Rottum", 2 },
            { "Rozenburg", 2 },
            { "Scherpenzeel", 2 },
            { "Spijk", 2 },
            { "Spijkerboor", 2 },
            { "Steenbergen", 2 },
            { "Valkenburg", 2 },
            { "Velp", 2 },
            { "Vianen", 2 },
            { "Vledderveen", 2 },
            { "Well", 2 },
            { "Winsum", 2 },
            { "Wirdum", 2 },
            { "Zevenhuizen", 2 },
            { "Zuidwolde", 2 },
        });
    }
}

public class Straatnamen
{
    [Test]
    public void Freqencies()
    {
        var nl = Adressen.Nederland;
        var counts = new Dictionary<char, int>();
        var names = new Dictionary<string, int>();

        foreach (var ch in nl.Plaatsen.SelectMany(p => p.Straten).SelectMany(s => StringFormatter.ToNonDiacritic(s.Naam))
            .Select(char.ToUpperInvariant))
        {
            if (!counts.TryAdd(ch, 1))
            {
                counts[ch]++;
            }
        }

        foreach (var naam in nl.Plaatsen
            .SelectMany(p => p.Straten)
            .Select(s => s.Naam))
        {
            if (!names.TryAdd(naam, 1))
            {
                names[naam]++;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Letter-frequenties");
        foreach (var kvp in counts.OrderByDescending(kvp => kvp.Value))
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value,8:#,##0}");
        }
    }
}

using Nederland.Adressen.IO;

namespace Nederland.Adressen;

/// <summary>Een postcode (gebied).</summary>
[DebuggerDisplay("{Code} ({Straat.Naam}), Adressen = {Adressen.Count}")]
public sealed class Postcode
{
    /// <summary>De postcode.</summary>
    public required PostalCode Code { get; init; }

    /// <summary>De straat behorende bij de postcode.</summary>
    public required Straat Straat { get; init; }

    /// <summary>De adressen onder de postcode.</summary>
    public IReadOnlyCollection<Adres> Adressen => adressen;

    /// <summary>Geeft een addres terug met het gegeven huisnummer, of maakt deze aan.</summary>
    [CollectionMutation]
    internal Adres Adres(AdresRange.Entry entry)
    {
        var adres = new Adres
        {
            Huisnummer = entry.Nummer,
            Toevoeging = entry.Toevoeging,
            Postcode = this,
        };

        adressen.Add(adres);

        return adres;
    }

    /// <summary>Geeft een addres terug met het gegeven huisnummer, of maakt deze aan.</summary>
    /// <param name="huisnummer">
    /// Het huisnummer van het adres.
    /// </param>
    [CollectionMutation]
    public Adres Adres(string huisnummer)
    {
        var digits = string.Concat(huisnummer.TakeWhile(char.IsAsciiDigit));
        var toevoeging = huisnummer[digits.Length..];

        var adres = new Adres
        {
            Huisnummer = HouseNumber.Parse(digits),
            Toevoeging = toevoeging,
            Postcode = this,
        };

        adressen.Add(adres);

        return adres;
    }

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly List<Adres> adressen = [];
}

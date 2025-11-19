namespace Nederland.Adressen;

/// <summary>Een plaats in Nederland.</summary>
[DebuggerDisplay("{Naam} ({Provincie.Naam}), Straten = {Straten.Count}")]
public sealed class Plaats
{
    /// <summary>De naam van de plaats.</summary>
    public required string Naam { get; init; }

    /// <summary>De provincie waar de plaats in ligt.</summary>
    public required Provincie Provincie { get; init; }

    /// <summary>De straten van de plaats.</summary>
    public IReadOnlyCollection<Straat> Straten => straten.Values;

    /// <summary>Geeft aan of een postcode in de range van postcodes ligt.</summary>
    /// <remarks>
    /// Dit is geen garantie dat de postcode ook daadwerkelijk voorkomt.
    /// Deze check zorgt er voor dat bij het zoeken op postocde de zoekruimte
    /// snel kan worden verkleind.
    /// </remarks>
    [Pure]
    public bool InRange(PostalCode postcode) => PostalCodes.Contains(postcode);

    /// <summary>Geeft een straat terug met de gegeven naam, of maakt deze aan.</summary>
    /// <param name="naam">
    /// De naam van de straat.
    /// </param>
    [CollectionMutation]
    public Straat Straat(string naam)
    {
        if (!straten.TryGetValue(naam, out var straat))
        {
            straat = new() { Naam = naam, Plaats = this };
            straten[naam] = straat;
        }
        return straat;
    }

    internal void Init() => PostalCodes = PostalCodeRange.Create(Straten.SelectMany(s => s.Postcodes).Select(c => c.Code));

    internal PostalCodeRange PostalCodes;

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly Dictionary<string, Straat> straten = [];
}

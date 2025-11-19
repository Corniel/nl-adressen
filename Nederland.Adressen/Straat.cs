namespace Nederland.Adressen;

/// <summary>Straat.</summary>
[DebuggerDisplay("{DebuggerDisplay}")]
public sealed class Straat
{
    /// <summary>De naam van de straat.</summary>
    public required string Naam { get; init; }

    /// <summary>De plaats waar de straat in ligt.</summary>
    public required Plaats Plaats { get; init; }

    /// <summary>De postcode(s) behorende bij de straat.</summary>
    public IReadOnlyCollection<Postcode> Postcodes => postcodes.Values;

    /// <summary>Geeft een postcode (gebied) terug met de gegeven code, of maakt deze aan.</summary>
    /// <param name="code">
    /// De postcode.
    /// </param>
    [CollectionMutation]
    public Postcode Postcode(PostalCode code)
    {
        if (!postcodes.TryGetValue(code, out var postcode))
        {
            postcode = new() { Code = code, Straat = this };
            postcodes[code] = postcode;
        }
        return postcode;
    }

    private readonly Dictionary<PostalCode, Postcode> postcodes = [];

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{Naam} ({Plaats.Naam}), Postcodes = {Postcodes.Count}, Adressen = {Postcodes.Sum(p => p.Adressen.Count)}";
}

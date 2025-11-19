namespace Nederland.Adressen;

/// <summary>Adreszoekopdrachten.</summary>
public static class Search
{
    /// <summary>Geeft de straat terug behorende bij de postcode (als deze bestaat).</summary>
    [Pure]
    public static Straat? Straat(this Adressen adressen, PostalCode postcode)
        => adressen.Provincies
            .Where(p => p.InRange(postcode))
            .SelectMany(p => p.Plaatsen)
            .Where(p => p.InRange(postcode))
            .SelectMany(p => p.Straten)
            .FirstOrDefault(p => p.Postcodes.Any(p => p.Code == postcode));
}

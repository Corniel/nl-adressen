namespace Nederland.Adressen;

/// <summary>Een uniek adres in Nederland.</summary>
[DebuggerDisplay("{DebuggerDisplay}")]
public sealed class Adres
{
    /// <summary>Het (numerieke gedeelt van het) huisnummer.</summary>
    public required HouseNumber Huisnummer { get; init; }

    /// <summary>De (optionele) toevoeging.</summary>
    /// <remarks>
    /// <see cref="string.Empty"/> voor afwezig.
    /// </remarks>
    public string Toevoeging { get; init; } = string.Empty;

    /// <summary>De postcode waar het adres onder valt.</summary>
    public required Postcode Postcode { get; init; }

    /// <inheritdoc />
    [Pure]
    public override string ToString() => $"{Huisnummer}{Toevoeging}";

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => $"{Postcode.Straat.Naam} {Huisnummer}{Toevoeging} ({Postcode.Code})";
}

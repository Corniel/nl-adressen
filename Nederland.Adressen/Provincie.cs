namespace Nederland.Adressen;

/// <summary>Nederlandse provincie.</summary>
[DebuggerDisplay("{Naam}, Plaatsen = {Plaatsen.Count}")]
public sealed class Provincie
{
    /// <summary>Drenthe (DR).</summary>
    public static readonly Provincie Drenthe /*.......*/ = new("DR", "Drenthe");

    /// <summary>Flevoland (FL).</summary>
    public static readonly Provincie Flevoland /*,,,,,*/ = new("FL", "Flevoland");

    /// <summary>Fryslân/Friesland (FR).</summary>
    public static readonly Provincie Fryslan /*.......*/ = new("FR", "Fryslân");

    /// <summary>Gelderland (GE).</summary>
    public static readonly Provincie Gelderland /*....*/ = new("GE", "Gelderland");

    /// <summary>Groningen (GR).</summary>
    public static readonly Provincie Groningen /*.....*/ = new("GR", "Groningen");

    /// <summary>Limburg (LI).</summary>
    public static readonly Provincie Limburg /*.......*/ = new("LI", "Limburg");

    /// <summary>Noord-Brabant (NB).</summary>
    public static readonly Provincie Noord_Brabant /*.*/ = new("NB", "Noord-Brabant");

    /// <summary>Noord-Holland (NH).</summary>
    public static readonly Provincie Noord_Holland /*.*/ = new("NH", "Noord-Holland");

    /// <summary>Overijssel (OV).</summary>
    public static readonly Provincie Overijssel /*....*/ = new("OV", "Overijssel");

    /// <summary>Utrecht (UT).</summary>
    public static readonly Provincie Utrecht /*.......*/ = new("UT", "Utrecht");

    /// <summary>Zeeland (ZE).</summary>
    public static readonly Provincie Zeeland /*.......*/ = new("ZE", "Zeeland");

    /// <summary>Zuid-Holland (ZH).</summary>
    public static readonly Provincie Zuid_Holland /*..*/ = new("ZH", "Zuid-Holland");

    private Provincie(string code, string naam)
    {
        Code = code;
        Naam = naam;
    }

    /// <summary>De naam van de provincie.</summary>
    public string Naam { get; }

    /// <summary>Het (tweede deel van de ISO 3166-2) code.</summary>
    /// <remarks>
    /// Zie https://nl.wikipedia.org/wiki/ISO_3166-2:NL.
    /// Dus `DR`, `FL`, etc.
    /// </remarks>
    public string Code { get; }

    /// <summary>De plaatsen binnen de provincie.</summary>
    public IReadOnlyCollection<Plaats> Plaatsen => plaatsen.Values;

    /// <summary>Geeft aan of een postcode in de range van postcodes ligt.</summary>
    /// <remarks>
    /// Dit is geen garantie dat de postcode ook daadwerkelijk voorkomt.
    /// Deze check zorgt er voor dat bij het zoeken op postocde de zoekruimte
    /// snel kan worden verkleind.
    /// </remarks>
    [Pure]
    public bool InRange(PostalCode postcode) => PostalCodes.Contains(postcode);

    /// <summary>Geeft een plaats terug met de gegeven naam, of maakt deze aan.</summary>
    [CollectionMutation]
    public Plaats Plaats(string naam)
    {
        if (!plaatsen.TryGetValue(naam, out var plaats))
        {
            plaats = new() { Naam = naam, Provincie = this };
            plaatsen[naam] = plaats;
        }
        return plaats;
    }

    internal void Init()
    {
        var lo = PostalCode.Parse("9999ZZ");
        var hi = PostalCode.Parse("1000AA");

        foreach (var plaats in Plaatsen)
        {
            plaats.Init();

            if (lo.CompareTo(plaats.PostalCodes.Lo) > 0)
                lo = plaats.PostalCodes.Lo;
            if (hi.CompareTo(plaats.PostalCodes.Hi) < 0)
                hi = plaats.PostalCodes.Hi;
        }

        PostalCodes = new PostalCodeRange(lo, hi);
    }

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly Dictionary<string, Plaats> plaatsen = [];

    private PostalCodeRange PostalCodes;
}

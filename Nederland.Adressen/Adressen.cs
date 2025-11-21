using System.Collections.Frozen;
using System.IO;
using Nederland.Adressen.IO;
using static Nederland.Adressen.Provincie;

namespace Nederland.Adressen;

/// <summary>Een collectie van (alle) adressen in Nederland.</summary>
public sealed class Adressen
{
    /// <summary>Initializes a new instance of the <see cref="Adressen"/> class.</summary>
    /// <remarks>
    /// No public initalization.
    /// </remarks>
    internal Adressen() => provincies = Provincies.ToFrozenDictionary(p => p.Naam, p => p);

    /// <summary>De (12) provincies.</summary>
    public ImmutableArray<Provincie> Provincies { get; } =
    [
        Drenthe,
        Flevoland,
        Fryslan,
        Gelderland,
        Groningen,
        Limburg,
        Noord_Brabant,
        Noord_Holland,
        Overijssel,
        Utrecht,
        Zeeland,
        Zuid_Holland,
    ];

    /// <summary>Alle plaatsen van Nederland.</summary>
    public IEnumerable<Plaats> Plaatsen => Provincies.SelectMany(p => p.Plaatsen);

    /// <summary>Alle straten van Nederland.</summary>
    public IEnumerable<Straat> Straten => Plaatsen.SelectMany(p => p.Straten);

    /// <summary>Selecteert een provincie.</summary>
    /// <param name="naam">
    /// De naam van de provincie.
    /// </param>
    /// <exception cref="ArgumentException">
    /// Voor onbekende provincie.
    /// </exception>
    [Pure]
    public Provincie Provincie(string naam)
        => provincies.TryGetValue(naam, out var provincie)
        ? provincie
        : throw new ArgumentException($"'De provincie {naam}' is onbekend.");

    private void Init()
    {
        foreach (var provincie in Provincies) provincie.Init();
    }

    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    private readonly FrozenDictionary<string, Provincie> provincies;

    /// <summary>Geeft alle adressen van Nederland terug.</summary>
    /// <remarks>
    /// Resultaat wordt gecached.
    /// </remarks>
    [Pure]
    public static Adressen Nederland
    {
        get
        {
            if (nl is null)
            {
#if NET9_0_OR_GREATER
                using var data_bin = typeof(Adressen).Assembly.GetManifestResourceStream("Nederland.Adressen.data.br") ?? Stream.Null;
                using var reader = AdressenReader.FromBrotli(data_bin);
#else
                using var data_bin = typeof(Adressen).Assembly.GetManifestResourceStream("Nederland.Adressen.data.zip") ?? Stream.Null;
                using var reader = AdressenReader.FromGZip(data_bin);
#endif
                nl = reader.ReadAdressen();
                nl.Init();
            }

            return nl;
        }
    }

    private static Adressen? nl;
}

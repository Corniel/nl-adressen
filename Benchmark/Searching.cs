using BenchmarkDotNet.Attributes;
using Qowaiv;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Nederland.Adressen;

namespace Benchmark;

public class Searching
{
    private readonly Adressen nl = Adressen.Nederland;
    private readonly List<Straat> straten = [];
    private readonly ImmutableArray<PostalCode> Codes;

    public Searching()
    {
        var rnd = new Random(42);
        Codes =
        [ ..nl.Straten
            .SelectMany(s => s.Postcodes)
            .Select(p => p.Code)
            .OrderBy(_ => rnd.Next())
            .Take(1000)
        ];
    }

    [Benchmark]
    public List<Straat> Straten_via_postcode()
    {
        straten.Clear();

        foreach (var postcode in Codes)
            straten.Add(nl.Provincies
                .Where(p => p.InRange(postcode))
                .SelectMany(p => p.Plaatsen)
                .Where(p => p.InRange(postcode))
                .SelectMany(p => p.Straten)
                .FirstOrDefault(p => p.Postcodes.Any(p => p.Code == postcode))!);

        return straten;
    }

    [Benchmark]
    public List<Straat> Straten_via_postcode_alt()
    {
        straten.Clear();

        foreach (var postcode in Codes)
            straten.Add(nl.Plaatsen
                .Where(p => p.InRange(postcode))
                .SelectMany(p => p.Straten)
                .FirstOrDefault(p => p.Postcodes.Any(p => p.Code == postcode))!);

        return straten;
    }
}

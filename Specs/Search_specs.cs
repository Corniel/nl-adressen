using Nederland.Adressen;

namespace Specs.Search_specs;

public class Searches
{
    [Test]
    public void Straat_via_postcode()
    {
        var nl = Adressen.Nederland;
        var plaats = nl.Straat(PostalCode.Parse("2628ZD"));
        plaats.Should().BeEquivalentTo(new { Naam = "Informaticalaan" });
    }
}

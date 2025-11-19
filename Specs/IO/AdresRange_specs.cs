using Nederland.Adressen.IO;

namespace Specs.IO.AdresRange_specs;

public class Parses
{
    [TestCase("3=16", 3, 16, "=")]
    [TestCase("3/31", 3, 31, "/")]
    [TestCase("546B", 546, 546, "B")]
    public void String(string str, int lo, int hi, string text)
    {
        AdresRange.Parse(str).Should().BeEquivalentTo(new AdresRange(lo, hi, text));
    }
}

public class Counts
{
    [TestCase("1=10", 10)]
    [TestCase("3/7", 3)]
    [TestCase("1/3", 2)]
    [TestCase("546B", 1)]
    public void String(string str, int count)
    {
        AdresRange.Parse(str).Count.Should().Be(count);
    }
}

public class Formats
{
    [TestCase(1, 1, "", "1")]
    [TestCase(1, 1, "B", "1B")]
    [TestCase(1, 2, "=", "1,2")]
    [TestCase(1, 3, "/", "1,3")]
    [TestCase(1, 11, "=", "1=11")]
    [TestCase(1, 11, "/", "1/11")]
    public void String(int lo, int hi, string text, string format)
    {
        new AdresRange(lo, hi, text).ToString().Should().Be(format);
    }
}

public class Iterates
{
    [Test]
    public void Single()
    {
        var range = new AdresRange(3, 3, "X");
        range.Should().BeEquivalentTo(
        [
             new AdresRange.Entry(3, "X")
        ]);
    }

    [Test]
    public void Even()
    {
        var range = new AdresRange(2, 8, "/");
        range.Should().BeEquivalentTo(
        [
            new AdresRange.Entry(2),
            new AdresRange.Entry(4),
            new AdresRange.Entry(6),
            new AdresRange.Entry(8),
        ]);
    }

    [Test]
    public void Oneven()
    {
        var range = new AdresRange(1, 5, "/");
        range.Should().BeEquivalentTo(
        [
            new AdresRange.Entry(1),
            new AdresRange.Entry(3),
            new AdresRange.Entry(5),
        ]);
    }

    [Test]
    public void Beide()
    {
        var range = new AdresRange(1, 4, "=");
        range.Should().BeEquivalentTo(
        [
            new AdresRange.Entry(1),
            new AdresRange.Entry(2),
            new AdresRange.Entry(3),
            new AdresRange.Entry(4),
        ]);
    }
}

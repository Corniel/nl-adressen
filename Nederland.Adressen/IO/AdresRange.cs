namespace Nederland.Adressen.IO;

internal readonly struct AdresRange(int lo, int hi, string text) : IReadOnlyCollection<AdresRange.Entry>
{
    public AdresRange(HouseNumber nummer, string toevoeging) : this((int)nummer, (int)nummer, toevoeging) { }

    public static readonly AdresRange Empty;

    public readonly int Lo = lo;
    public readonly int Hi = hi;
    public readonly string Text = text;

    public bool HasValue => Hi is not 0;

    public int Count
    {
        get
        {
            if (Lo == Hi) return 1;
            else return Text is "="
                ? Hi - Lo + 1
                : (Hi - Lo) / 2 + 1;
        }
    }

    public int Step
    {
        get
        {
            if (Lo == Hi) return 0;
            else return Text is "="
                    ? 1
                    : 2;
        }
    }

    [Pure]
    public AdresRange? Merge(AdresRange other)
    {
        // toevoegingen kunnen niet gemereged worden.
        if (other.Text is { Length: > 0 } ||
            other.Step is not 0 ||
            (Count is 1 && Text is { Length: > 0 })) return null;

        var step = other.Lo - Hi;

        // step van 2 toevoegen als de step niet 1 ìs
        // step van 1 toevoegen als de step niet 2 is
        if ((step is 2 && Step is not 1) ||
            (step is 1 && Step is not 2))
        {
            return new(Lo, other.Lo, step is 1 ? "=" : "/");
        }
        else
        {
            return null;
        }
    }

    [Pure]
    public override string ToString() => Count switch
    {
        1 => $"{Lo}{Text}",
        2 => $"{Lo},{Hi}",
        _ => $"{Lo}{Text}{Hi}",
    };

    [Pure]
    public IEnumerator<Entry> GetEnumerator()
    {
        if (Count is 1) yield return new(Lo, Text);
        else
        {
            var step = Text is "=" ? 1 : 2;

            for (var n = Lo; n <= Hi; n += step)
            {
                yield return new(n);
            }
        }
    }

    [Pure]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    [Pure]
    public static AdresRange Parse(string str)
    {
        if ((Contains('/') ?? Contains('=')) is { } split)
        {
            var lo = int.Parse(str.AsSpan(..split));
            var hi = int.Parse(str.AsSpan(split + 1));
            var text = str.Substring(split, 1);
            return new(lo, hi, text);
        }
        else
        {
            var digits = string.Concat(str.TakeWhile(char.IsAsciiDigit));
            var lo = int.Parse(digits);
            return new(lo, lo, str[digits.Length..]);
        }

        int? Contains(char c)
        {
            var i = str.IndexOf(c);
            return i >= 0 ? i : null;
        }
    }

    public readonly record struct Entry(HouseNumber Nummer, string Toevoeging = "");
}

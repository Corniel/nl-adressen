namespace Nederland.Adressen;

internal readonly struct PostalCodeRange(PostalCode lo, PostalCode hi)
{
    public readonly PostalCode Lo = lo;

    public readonly PostalCode Hi = hi;

    [Pure]
    public bool Contains(PostalCode postcode)
        => postcode.CompareTo(Lo) >= 0
        && postcode.CompareTo(Hi) <= 0;

    /// <inheritdoc />>
    [Pure]
    public override string ToString() => $"[{Lo}-{Hi}]";

    [Pure]
    public static PostalCodeRange Create(IEnumerable<PostalCode> codes)
    {
        var lo = PostalCode.Parse("9999ZZ");
        var hi = PostalCode.Parse("1000AA");

        foreach (var code in codes)
        {
            if (lo.CompareTo(code) > 0)
                lo = code;
            else if (hi.CompareTo(code) < 0)
                hi = code;
        }

        return new PostalCodeRange(lo, hi);
    }
}

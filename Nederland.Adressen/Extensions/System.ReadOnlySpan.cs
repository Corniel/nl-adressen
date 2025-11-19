namespace System;

internal static class ReadOnlySpanExtensions
{
    extension(ReadOnlySpan<char> text)
    {
        [Pure]
        public bool Matches(string other) => text.SequenceEqual(other);
    }
}

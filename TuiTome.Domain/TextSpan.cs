namespace TuiTome.Domain
{
    /// <summary>Half-open [Start, End) span in the underlying text buffer.</summary>
    public readonly struct TextSpan
    {
        public int Start { get; }
        public int Length { get; }
        public int End => Start + Length;

        public TextSpan(int start, int length)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(start);
            ArgumentOutOfRangeException.ThrowIfNegative(length);
            Start = start; Length = length;
        }

        public bool Contains(int position) => position >= Start && position < End;
    }
}

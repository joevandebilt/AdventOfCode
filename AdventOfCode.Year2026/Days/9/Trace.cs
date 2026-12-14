using AdventOfCode.Shared.Models;

namespace AdventOfCode.Year2026.Days.DayNine
{
    enum TraceType
    {
        Obstruction,
        Damaged,
        Vertical,
        Horizontal,
        BelowRight,
        BelowLeft,
        AboveRight,
        AboveLeft
    }

    internal record Trace : Coordinate
    {
        public char Tile { get; set; }
        public TraceType Type => Tile switch
        {
            '.' => TraceType.Damaged,
            '#' => TraceType.Obstruction,
            '|' => TraceType.Vertical,
            '-' => TraceType.Horizontal,
            'F' => TraceType.BelowRight,
            '7' => TraceType.BelowLeft,
            'L' => TraceType.AboveRight,
            'J' => TraceType.AboveLeft,
            _ => throw new ArgumentOutOfRangeException(nameof(Tile), $"Unexpected tile type: {Tile}")
        };
    }
}

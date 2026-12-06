using AdventOfCode.Shared.Models;

namespace AdventOfCode.Year2026.Days.DaySix
{
    public record Light : Coordinate
    {
        public int Id { get; init; }
        public bool Mapped { get; set; }
        public HashSet<int> Connections { get; init; } = [];
    }
}

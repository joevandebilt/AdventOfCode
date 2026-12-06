using AdventOfCode.Shared.Models;

namespace AdventOfCode.Year2026.Days.DaySix
{
    public record Light : Coordinate
    {
        public int Id { get; set; }
        public bool Mapped { get; set; } = false;
        public HashSet<int> Connections { get; set; } = new();
    }
}

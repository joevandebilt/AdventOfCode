using AdventOfCode.Shared.Models;

namespace AdventOfCode.Year2026.Days.DayThree
{
    public record Tree : Coordinate 
    {
        public Tree(int row, int col) : base(row, col) { }
    }
}

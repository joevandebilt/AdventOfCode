using AdventOfCode.Shared.Base;
using AdventOfCode.Shared.Enums;

namespace AdventOfCode.Year2026.Days.DayNine;

public class DayNineMain() : AdventOfCodeDay(Day.Nine, true)
{
    public override async Task Run()
    {
        var linesOfInput = await LoadFile();

        var traces = new List<Trace>();
        for (int row = 0; row < linesOfInput.Count; row++)
        {
            var line = linesOfInput[row];
            for (int col = 0; col < line.Length; col++)
            {
                var tile = line[col];
                var trace = new Trace
                {
                    Row = row,
                    Column = col,
                    Tile = tile
                };
                traces.Add(trace);
            }
        }

        SetResult1(-1);
        SetResult2(-1);

        await base.Run();
    }
}
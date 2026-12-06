using AdventOfCode.Shared.Base;
using AdventOfCode.Shared.Enums;

namespace AdventOfCode.Year2026.Days.DayThree;

public class DayThreeMain() : AdventOfCodeDay(Day.Three, false)
{
    private const char Tree = '#';

    public override async Task Run()
    {
        var linesOfInput = await LoadFile();

        HashSet<Tree> trees = linesOfInput.SelectMany((line, row) =>
        {
            return line.Select((val, col) => new { val, col })
                        .Where(x => x.val == Tree)
                        .Select(x => new Tree(row, x.col));
        }).ToHashSet();

        var squares = 0;
        foreach (var topLeft in trees)
        {
            //only look to the right so we don't look backwards on w'orselves
            var treesRight = trees.Where(t => t.Row == topLeft.Row && t.Column > topLeft.Column).ToList();
            if (treesRight.Count <= 0) continue;
            foreach (var topRight in treesRight)
            {
                var distance = topRight.Column - topLeft.Column;
                var bottomRow = topLeft.Row + distance;

                var bottomLeft = new Tree(bottomRow, topLeft.Column);
                var bottomRight = new Tree(bottomRow, topRight.Column);

                if (!trees.Contains(bottomLeft) || !trees.Contains(bottomRight)) continue;
                WriteLine($"Found Square of trees at [ [{topLeft.Reference}],[{topRight.Reference}],[{bottomLeft.Reference}],[{bottomRight.Reference}] ] ]");
                squares++;
            }
        }
        SetResult1(squares);

        //don't need to repeat first phase, just look for other trees on diagonal paths
        var additionalSquares = squares;
        foreach (var topLeft in trees)
        {
            //only look to the right so we don't look backwards on w'orselves
            var treesRight = trees.Where(t => t.Row > topLeft.Row && t.Column > topLeft.Column);
            foreach (var topRight in treesRight)
            {
                var a = topRight.Row - topLeft.Row;
                var b = topRight.Column - topLeft.Column;

                var bottomRight = new Tree(topRight.Row + b, topRight.Column - a);
                if (!trees.Contains(bottomRight))
                    continue;

                var bottomLeft = new Tree(bottomRight.Row - a, bottomRight.Column - b);
                if (!trees.Contains(bottomLeft))
                    continue;
                 
                WriteLine($"Found diagonal Square of trees at [ [{topLeft.Reference}],[{topRight.Reference}],[{bottomLeft.Reference}],[{bottomRight.Reference}] ] ]");
                additionalSquares++;
                
            }
        }

        SetResult2(additionalSquares);

        await base.Run();
    }
}

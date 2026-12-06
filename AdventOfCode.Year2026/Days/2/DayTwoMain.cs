using AdventOfCode.Shared.Base;
using AdventOfCode.Shared.Enums;

namespace AdventOfCode.Year2026.Days.DayTwo;

public class DayTwoMain() : AdventOfCodeDay(Day.Two, false)
{
    private const string Colours = "roygbv";
    public override async Task Run()
    {
        var linesOfInput = await LoadFile(forceLower: true);
        var instructions = string.Concat(linesOfInput).ToList();

        var distance = RunProgram(instructions);
        SetResult1(distance);

        var current = 'r';
        var cycles = instructions.Count;        
        List<char> modifiedProgram = [];
        for (var i = 0; i < cycles; i++)
        {
            var done = false;
            List<char> butNot = [];
            while (!done)
            {
                var bestMove = LongestDistance(current, butNot);
                var idx = instructions.IndexOf(bestMove);
                if (idx < 0)
                    butNot.Add(bestMove);
                else
                {
                    modifiedProgram.Add(bestMove);
                    instructions.RemoveAt(idx);
                    current = bestMove;
                    done = true;
                }
            }
        }

        distance = RunProgram([.. modifiedProgram]);
        SetResult2(distance);
        await base.Run();
    }

    private int RunProgram(List<char> instructions)
    {        
        var dist = 0;
        var current = 'r';
        var length = instructions.Count;
        for (var i = 0; i < length; i++)
        {
            var target = instructions.ElementAt(i);
            var travelled = CalcDistance(current, target);

            WriteLine($"{current}->{target} = {travelled}");

            dist += travelled;
            current = target;
        }
        return dist;
    }

    private static int CalcDistance(char current, char target)
    {
        var curVal = Colours.IndexOf(current);
        var targetVal = Colours.IndexOf(target);

        var result = targetVal - curVal;
        return result <= 0 ? result + 6 : result;
    }

    private static char LongestDistance(char current, IEnumerable<char> butNot)
    {
        var validColours = Colours.Where(d => !butNot.Contains(d)).ToList();
        var farthest = validColours.OrderByDescending(d => CalcDistance(current, d)).ToList();
        return farthest.First();
    }
}

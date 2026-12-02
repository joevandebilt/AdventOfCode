using AdventOfCode.Shared.Base;
using AdventOfCode.Shared.Enums;

namespace AdventOfCode.Year2026.Days.DayTwo;

public class DayTwoMain : AdventOfCodeDay
{
    private const bool _debugging = false;
    public DayTwoMain() : base(Day.Two, _debugging) { }

    private Dictionary<char, int> distances = new Dictionary<char, int>
        {
            {'r', 1 },
            {'o', 2 },
            {'y', 3 },
            {'g', 4 },
            {'b', 5 },
            {'v', 6 },
        };

    public override async Task Run()
    {
        Dictionary<int, int> inventory = new();

        var linesOfInput = await LoadFile(forceLower: true);
        var instructions = string.Concat(linesOfInput).ToList();

        var distance = runProgram(instructions);
        SetResult1(distance);

        var current = 'r';
        int cycles = instructions.Count;        
        List<char> modifiedProgram = new();
        for (int i = 0; i < cycles; i++)
        {
            bool done = false;
            List<char> butNot = new();
            while (!done)
            {
                var bestMove = longestDistance(current, butNot);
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

        distance = runProgram(modifiedProgram.ToArray());
        SetResult2(distance);
        await base.Run();
    }

    private int runProgram(IEnumerable<char> instructions)
    {        
        int dist = 0;
        var current = 'r';
        int length = instructions.Count();
        for (int i = 0; i < length; i++)
        {
            var target = instructions.ElementAt(i);
            var travelled = calcDistance(current, target);

            WriteLine($"{current}->{target} = {travelled}");

            dist += travelled;
            current = target;
        }
        return dist;
    }

    private int calcDistance(char current, char target)
    {
        /*
               r  o  y  g  b  v
            r  0  1  2  3  4  5
            o  5  0  1  2  3  4
            y  4  5  0  1  2  3
            g  3  4  5  0  1  2
            b  2  3  4  5  0  1
            v  1  2  3  4  5  0
        
            r->o = 2-1 = 1
            o->b = 5-2 = 3
            b->b = 5-5 = 0
            b->v = 6-5 = 1
            v->b = 5-6 = -1
        */

        var curVal = distances[current];
        var targetVal = distances[target];

        var result = targetVal - curVal;
        return result <= 0 ? result + 6 : result;
    }

    private char longestDistance(char current, IEnumerable<char> butNot)
    {
        var furtherst = distances.Where(d => !butNot.Contains(d.Key)).OrderByDescending(d => calcDistance(current, d.Key));
        return furtherst.First().Key;
    }
}

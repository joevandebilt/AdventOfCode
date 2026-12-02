using AdventOfCode.Shared.Base;
using AdventOfCode.Shared.Enums;
using System.Numerics;

namespace AdventOfCode.Year2026.Days.DayOne;
public class DayOneMain : AdventOfCodeDay
{
    private const bool _debugging = false;
    public DayOneMain() : base(Day.One, _debugging) { }

    public override async Task Run()
    {
        Dictionary<int, int> inventory = new();

        var linesOfInput = await LoadFile();
        linesOfInput.ForEach((value) =>
        {
            if (int.TryParse(value, out int id))
            {
                inventory.TryAdd(id, 0);
                inventory[id]++;
            }
        });

        var ordered = inventory.OrderByDescending(x => x.Value).ToList();
        var top3 = ordered.Take(3);
        var bottom3 = ordered.TakeLast(3);

        SetResult1(productKeys(top3));
        SetResult2(productKeys(bottom3));
        await base.Run();
    }

    private long productKeys(IEnumerable<KeyValuePair<int, int>> elements)
    {
        return elements.Select(x => x.Key).Aggregate(1, (a, b) => a * b);
    }
}

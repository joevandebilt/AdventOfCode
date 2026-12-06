using AdventOfCode.Shared.Base;
using AdventOfCode.Shared.Enums;

namespace AdventOfCode.Year2026.Days.DayOne;

public class DayOneMain() : AdventOfCodeDay(Day.One, false)
{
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

        SetResult1(ProductKeys(top3));
        SetResult2(ProductKeys(bottom3));
        await base.Run();
    }

    private long ProductKeys(IEnumerable<KeyValuePair<int, int>> elements)
    {
        return elements.Select(x => x.Key).Aggregate(1, (a, b) => a * b);
    }
}

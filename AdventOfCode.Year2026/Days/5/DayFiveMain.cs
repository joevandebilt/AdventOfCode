using AdventOfCode.Shared.Base;
using AdventOfCode.Shared.Enums;

namespace AdventOfCode.Year2026.Days.DayFive;

public class DayFiveMain : AdventOfCodeDay
{
    private const bool _debugging = false;
    public DayFiveMain() : base(Day.Five, _debugging) { }

    public override async Task Run()
    {
        var linesOfInput = await LoadFile();

        var buttons = string.Concat(linesOfInput)
            .Split(' ')
            .Select(b => new Button(b))
            .ToList();

        HashSet<long> results = [0];
        CalculateCombos(buttons, results, limit: 3);

        SetResult1(results.Sum());

        WriteLine("\n\tStarting Part 2\n");

        results = [0];
        var work = new Thread(new ThreadStart(() => CalculateCombos(buttons, results)), 10000000);
        
        work.Start();
        work.Join();

        SetResult2(results.Sum());

        await base.Run();
    }

    private enum CalcMode
    {
        ThreeButtons,
        ScreenDisplay
    };

    private void CalculateCombos(List<Button> buttons, HashSet<long> results, ButtonCombo? curCombo = null, int? limit = 0)
    {
        if (limit > 0 && curCombo?.ButtonsPressed.Count >= limit)
        {
            return;
        }            

        List<ButtonCombo> combosCreated = [];
        foreach (var button in buttons)
        {
            var combo = new ButtonCombo { ButtonsPressed = curCombo?.ButtonsPressed.ToList() ?? new(), Result = curCombo?.Result ?? 0 };

            PressButton(combo, button);

            combosCreated.Add(combo);
        }

        var goodCombos = combosCreated;
        if (limit == 0)
        {
            //We are running limitless so we only want to drop another level if this button press is not a dead end
            goodCombos = combosCreated.Where(cc => cc.Result != curCombo?.Result && !results.Contains(cc.Result)).ToList();
        }

        foreach (var buttonCombo in goodCombos)
        {
            WriteLine(buttonCombo.Print());
            results.Add(buttonCombo.Result);
            CalculateCombos(buttons, results, buttonCombo, limit);
        }
    }

    private void PressButton(ButtonCombo combo, Button button)
    {
        combo.ButtonsPressed.Add(button);

        var screen = combo.Result;
        screen = button.Operand switch
        {
            Operand.Append => Append(screen, button.Value.GetValueOrDefault()),
            Operand.Multiply => Multiply(screen, button.Value.GetValueOrDefault()),
            Operand.Divide => Divide(screen, button.Value.GetValueOrDefault()),
            Operand.Replace => Replace(screen, button.Value.GetValueOrDefault(), button.Substitute.GetValueOrDefault()),
            Operand.Octal => Octal(screen),
            Operand.Backspace => Backspace(screen),
            _ => throw new ArgumentOutOfRangeException("Operand Not Recognised")
        };

        if (screen <= 9999)
            combo.Result = screen;
    }

    private long CalculateButtonPressed(List<Button> buttons)
    {
        long screen = 0;
        foreach (var button in buttons)
        {
            screen = button.Operand switch
            {
                Operand.Append => Append(screen, button.Value.GetValueOrDefault()),
                Operand.Multiply => Multiply(screen, button.Value.GetValueOrDefault()),
                Operand.Divide => Divide(screen, button.Value.GetValueOrDefault()),
                Operand.Replace => Replace(screen, button.Value.GetValueOrDefault(), button.Substitute.GetValueOrDefault()),
                Operand.Octal => Octal(screen),
                Operand.Backspace => Backspace(screen),
                _ => throw new ArgumentOutOfRangeException("Operand Not Recognised")
            };
        }
        return screen;
    }

    private long Append(long screen, int val)
    {
        var screenAsText = screen.ToString();
        screenAsText += val;
        return long.Parse(screenAsText);
    }

    private long Multiply(long screen, int val)
    {
        return screen * val;
    }

    private long Divide(long screen, int val)
    {
        var result = Math.Floor((double)screen / val);
        return (long)result;
    }

    private long Replace(long screen, int val, int sub)
    {
        var screenAsText = screen.ToString();
        var find = val.ToString();
        var replace = sub.ToString();

        return long.Parse(screenAsText.Replace(find, replace));
    }

    private long Octal(long screen)
    {
        return long.Parse(Convert.ToString(screen, 8));
    }

    private long Backspace(long screen)
    {
        var screenAsText = screen.ToString();
        var substr = screenAsText.Substring(0, screenAsText.Length - 1);
        if (string.IsNullOrWhiteSpace(substr))
            return 0;

        return long.Parse(substr);
    }
}

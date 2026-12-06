using System.Globalization;
using AdventOfCode.Shared.Enums;

namespace AdventOfCode.Shared.Base;

public partial class AdventOfCodeDay
{
    private readonly DateTime _init;
    private DateTime _part1TimeResult;
    private DateTime _part2TimeResult;

    private string? _part1Result;
    private string? _part2Result;

    protected readonly bool DebugMode;

    private char _loadingChar = '|';

    public int DayOfAdvent { get; }

    protected AdventOfCodeDay(Day dayOfAdvent, bool debugMode)
    {
        DayOfAdvent = (int)dayOfAdvent;
        DebugMode = debugMode;
        _init = DateTime.Now;

        Console.CursorVisible = false;
    }

    public virtual async Task Run()
    {
        WriteLine($"Day {DayOfAdvent} Completed");
        await Task.CompletedTask;
    }
    public async Task PrintResult()
    {
        Console.WriteLine($"Day {DayOfAdvent} Part 1 Result:\t{_part1Result} ({_part1TimeResult.Subtract(_init).TotalMilliseconds}ms)");
        Console.WriteLine($"Day {DayOfAdvent} Part 2 Result:\t{_part2Result} ({_part2TimeResult.Subtract(_init).TotalMilliseconds}ms)");
        await Task.CompletedTask;
    }

    protected void SetResult1(double result) => SetResult1(result.ToString(CultureInfo.InvariantCulture));
    protected void SetResult1(string result)
    {
        _part1Result = result;
        _part1TimeResult = DateTime.Now;
    }
    protected void SetResult2(double result) => SetResult2(result.ToString(CultureInfo.InvariantCulture));
    protected void SetResult2(string result)
    {
        _part2Result = result;
        _part2TimeResult = DateTime.Now;
    }

    private string GetCurrentFilePath()
    {
        var type = this.GetType();
        var projectName = type.Assembly.GetName().Name ?? type.Name;
        return Path.Combine(Environment.CurrentDirectory, projectName, "Days", DayOfAdvent.ToString());
    }

    protected async Task<List<string>> LoadFile(bool forceLower = true)
    {
        List<string> linesOfInput = [];
        var currentDir = GetCurrentFilePath();
        var inputPath = Path.Combine(currentDir, "Input.txt");

        if (!File.Exists(inputPath))
            throw new ArgumentException($"input.txt not found for day {DayOfAdvent}");

        using var reader = new StreamReader(inputPath);
        while (await reader.ReadLineAsync() is { } line)
        {
            linesOfInput.Add(forceLower ? line.ToLowerInvariant() : line);
        }

        return linesOfInput;
    }

    public virtual bool Validate()
    {
        var currentDir = GetCurrentFilePath();
        var inputPath = Path.Combine(currentDir, "Input.txt");
        return File.Exists(inputPath);
    }

    protected void WriteLine(string line)
    {
        if (DebugMode)
            Console.WriteLine(line);
    }

    protected void Write(string line)
    {
        if (DebugMode)
            Console.Write(line);
    }

    protected void Clear()
    {
        if (!DebugMode) return;
        Console.Clear();
        Console.WriteLine("\e\u005b\u0033\u004a");
        Console.Clear();
    }
    protected void ResetCursor()
    {
        if (DebugMode)
            Console.SetCursorPosition(0, 0);
    }

    protected void SetCursor(int left, int top)
    {
        if (DebugMode)
            Console.SetCursorPosition(left, top);
    }

    protected void Update(string input)
    {
        if (!DebugMode) return;
        var (_, top) = Console.GetCursorPosition();
        _loadingChar = _loadingChar switch
        {
            '|' => '/',
            '/' => '-',
            '-' => '\\',
            _ => '|'
        };

        Console.SetCursorPosition(0, top);
        Console.Write($"{_loadingChar} {input}");
    }

    protected void Complete(string input = "Task Complete")
    {
        if (!DebugMode) return;
        var (_, top) = Console.GetCursorPosition();
        Console.SetCursorPosition(0, top);
        Console.WriteLine($"* {input}");
    }

    protected void WriteLinePlus(int plus, string line)
    {
        if (!DebugMode) return;
        var (left, top) = Console.GetCursorPosition();
        var bufferHeight = top + plus;

        if (bufferHeight + 1 > Console.BufferHeight)
            Console.BufferHeight = bufferHeight + 1;

        Console.SetCursorPosition(0, bufferHeight);
        Console.WriteLine(line);
        Console.SetCursorPosition(left, top);
    }

}

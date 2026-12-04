using AdventOfCode.Shared.Enums;

namespace AdventOfCode.Shared.Base;

public partial class AdventOfCodeDay
{
    private DateTime init;
    private DateTime part1TimeResult;
    private DateTime part2TimeResult;

    private string part1Result;
    private string part2Result;

    private readonly int _dayOfAdvent;
    private readonly bool _debugMode;

    private char loadingChar = '|';

    public int DayOfAdvent => _dayOfAdvent;

    public AdventOfCodeDay(Day dayOfAdvent, bool debugMode)
    {
        _dayOfAdvent = (int)dayOfAdvent;
        _debugMode = debugMode;
        init = DateTime.Now;

        Console.CursorVisible = false;
    }

    public virtual async Task Run()
    {
        WriteLine($"Day {_dayOfAdvent} Completed");
        await Task.CompletedTask;
    }
    public async Task PrintResult()
    {
        Console.WriteLine($"Day {_dayOfAdvent} Part 1 Result:\t{part1Result} ({part1TimeResult.Subtract(init).TotalMilliseconds}ms)");
        Console.WriteLine($"Day {_dayOfAdvent} Part 2 Result:\t{part2Result} ({part2TimeResult.Subtract(init).TotalMilliseconds}ms)");
        await Task.CompletedTask;
    }

    protected void SetResult1(double result) => SetResult1(result.ToString());
    protected void SetResult1(string result)
    {
        part1Result = result;
        part1TimeResult = DateTime.Now;
    }
    protected void SetResult2(double result) => SetResult2(result.ToString());
    protected void SetResult2(string result)
    {
        part2Result = result;
        part2TimeResult = DateTime.Now;
    }

    protected string GetCurrentFilePath()
    {
        var type = this.GetType();
        string projectName = type.Assembly.GetName().Name ?? type.Name;
        return Path.Combine(Environment.CurrentDirectory, projectName, "Days", _dayOfAdvent.ToString());
    }

    protected async Task<List<string>> LoadFile(bool forceLower = true)
    {
        List<string> linesOfInput = new();
        string currentDir = GetCurrentFilePath();
        string inputPath = Path.Combine(currentDir, "Input.txt");

        if (!File.Exists(inputPath))
            throw new ArgumentException($"input.txt not found for day {_dayOfAdvent}");

        using (var reader = new StreamReader(inputPath))
        {
            string? line = string.Empty;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                linesOfInput.Add(forceLower ? line.ToLower() : line);
            }
        }
        return linesOfInput;
    }

    public virtual bool Validate()
    {
        string currentDir = GetCurrentFilePath();
        string inputPath = Path.Combine(currentDir, "Input.txt");
        return File.Exists(inputPath);
    }

    protected void WriteLine(string line)
    {
        if (_debugMode)
            Console.WriteLine(line);
    }

    protected void Write(string line)
    {
        if (_debugMode)
            Console.Write(line);
    }

    protected void Clear()
    {
        if (_debugMode)
        {
            Console.Clear();
            Console.WriteLine("\x1b[3J");
            Console.Clear();
        }
    }
    protected void ResetCursor()
    {
        if (_debugMode)
            Console.SetCursorPosition(0, 0);
    }

    protected void SetCursor(int left, int top)
    {
        if (_debugMode)
            Console.SetCursorPosition(left, top);
    }

    protected (int left, int top) GetCursor() => Console.GetCursorPosition();

    protected void Update(string input)
    {
        if (_debugMode)
        {
            var (left, top) = Console.GetCursorPosition();
            loadingChar = loadingChar switch
            {
                '|' => '/',
                '/' => '-',
                '-' => '\\',
                '\\' => '|',
                _ => '|'
            };

            Console.SetCursorPosition(0, top);
            Console.Write($"{loadingChar} {input}");
        }
    }

    protected void Complete(string input = "Task Complete")
    {
        if (_debugMode)
        {
            var (left, top) = Console.GetCursorPosition();
            Console.SetCursorPosition(0, top);
            Console.WriteLine($"* {input}");
        }
    }

    protected void WriteLinePlus(int plus, string line)
    {
        if (_debugMode)
        {
            var (left, top) = Console.GetCursorPosition();
            var bufferHeight = top + plus;

            if (bufferHeight + 1 > Console.BufferHeight)
                Console.BufferHeight = bufferHeight + 1;

            Console.SetCursorPosition(0, bufferHeight);
            Console.WriteLine(line);
            Console.SetCursorPosition(left, top);
        }
    }

}

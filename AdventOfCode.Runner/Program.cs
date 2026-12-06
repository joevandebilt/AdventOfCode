using AdventOfCode.Shared.Base;
using System.Reflection;

namespace AdventOfCode.Runner;

public abstract class Program
{
    private static void Main()
    {
        var tasks = new List<Task>();

        //Get all the runners
        var yearAssemblies = Directory.EnumerateFiles(AppDomain.CurrentDomain.BaseDirectory, "AdventOfCode.Year*.dll")
            .Select(assemblyPath => AppDomain.CurrentDomain.Load(AssemblyName.GetAssemblyName(assemblyPath)))
            .OrderByDescending(a => a.GetName().Name, StringComparer.Ordinal)
            .ToList();

        Console.Clear();
        Console.WriteLine($"Welcome to Advent of Code! - Found {yearAssemblies.Count} year runner projects");
        Console.WriteLine("Please Select a year\n\r> \t{0}", string.Join("\n\r\t", yearAssemblies.Select(y => y.GetName().Name)));
        
        const int firstLine = 2;
        var selected = 0;
        ConsoleKey key;
        do
        {
            key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                {
                    if (selected > 0)
                    {
                        selected--;
                    }

                    break;
                }
                case ConsoleKey.DownArrow:
                {
                    if (selected < yearAssemblies.Count-1)
                    {
                        selected++;
                    }

                    break;
                }
            }

            Console.SetCursorPosition(0, firstLine);
            for (var i = 0; i < yearAssemblies.Count; i++)
            {
                if (i == selected)
                {
                    Console.Write(">");
                }
                Console.WriteLine(" \t{0}", yearAssemblies[i].GetName().Name);
            }
        } while (key != ConsoleKey.Enter);

        Console.Clear();

        var runnerType = typeof(AdventOfCodeDay);
        var selectedYearAssembly = yearAssemblies[selected];        
        var runners = selectedYearAssembly.GetTypes()
                .Where(type => runnerType.IsAssignableFrom(type) && !type.IsAbstract && type != runnerType)
                .Select(type => (AdventOfCodeDay)Activator.CreateInstance(type)!)
                .ToList();

        Console.WriteLine($"Got {runners.Count} days to run code for");

        
        //Run the tasks
        tasks.AddRange(runners.Where(a => a.Validate()).Select(a => a.Run()));
        Task.WaitAll(tasks);

        Console.WriteLine("\n\n\t---Results---\n\n");

        //Print results
        tasks.AddRange(runners.OrderBy(a => a.DayOfAdvent).Select(a => a.PrintResult()));
        Task.WaitAll(tasks);
    }
}
using System.Diagnostics;
using AdventOfCode2026;

// Kör en viss dag/del:
//   - Från terminalen:  dotnet run -- 3 2   (dag 3, del 2)
//   - Från Visual Studio (F5): du får frågor i konsolen

int day = args.Length > 0 ? int.Parse(args[0]) : Ask("Dag (1-12): ");
int part = args.Length > 1 ? int.Parse(args[1]) : Ask("Del (1-2): ");

var type = Type.GetType($"AdventOfCode2026.Day{day}.Part{part}");
if (type is null || Activator.CreateInstance(type) is not ISolution solution)
{
    Console.WriteLine($"Hittade ingen lösning för dag {day} del {part}.");
    return;
}

string inputPath = Path.Combine(AppContext.BaseDirectory, $"day{day}", "input", "input.txt");
if (!File.Exists(inputPath))
{
    Console.WriteLine($"Hittade ingen input. Skapa day{day}\\input\\input.txt och klistra in din puzzle input.");
    return;
}
string[] lines = File.ReadAllLines(inputPath);

var sw = Stopwatch.StartNew();
object result = solution.Solve(lines);
sw.Stop();

Console.WriteLine($"Dag {day} del {part}: {result}");
Console.WriteLine($"({sw.Elapsed.TotalMilliseconds:0.##} ms)");

static int Ask(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value)) return value;
    }
}

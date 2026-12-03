using System.Diagnostics;
using AoC2026.Common;

Directory.SetCurrentDirectory(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..")));

var solvers = new Dictionary<int, Func<ISolver>>
{
    { 1, () => new AoC2026.Day01.Solver(new InputReader("01").ReadFile()) },
    { 2, () => new AoC2026.Day02.Solver(new InputReader("02").ReadFile()) },
    { 3, () => new AoC2026.Day03.Solver(new InputReader("03").ReadFile()) },
};

foreach (var day in solvers.Keys)
{
    Console.WriteLine($"--- Solving Day {day:D2} ---");
    var solver = solvers[day]();
    try
    {
        var stopwatch = Stopwatch.StartNew();
        Console.WriteLine("Part 1: " + solver.SolveOne());
        stopwatch.Stop();
        Console.WriteLine($"Execution time Part 1: {stopwatch.ElapsedMilliseconds} ms");
                
        var stopwatch2 = Stopwatch.StartNew();
        Console.WriteLine("Part 2: " + solver.SolveTwo());
        stopwatch2.Stop();
        Console.WriteLine($"Execution time Part 2: {stopwatch2.ElapsedMilliseconds} ms");
        Console.WriteLine();
    }
    catch (Exception e)
    {
        Console.WriteLine("Not fully implemented yet. " + e);
                
    }
}
namespace AoC2026.Common;

public class InputReader
{
    private readonly string _day;

    public InputReader(string day)
    {
        this._day = day;
    }

    public List<string> ReadFile()
    {
        var stringList = new List<string>();

        using var streamReader = new StreamReader(Path.Combine($"Day{_day}", "Input.txt"));
        while (streamReader.ReadLine() is { } line)
        {
            stringList.Add(line);
        }

        return stringList;
    }
}
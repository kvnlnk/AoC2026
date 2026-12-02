using AoC2026.Common;

namespace AoC2026.Day01;

public class Solver : ISolver
{
    public List<int> Input { get; }


    public Solver(List<string> input)
    {
        Input = input.ConvertAll(int.Parse);
    }

    public int SolveOne()
    {
        var dictionary = CountNumbers();
        var sortedDictionary = dictionary.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value);
        return CalcProduct(sortedDictionary);
    }

    public int SolveTwo()
    {
        var dictionary = CountNumbers();
        var sortedDictionary = dictionary.OrderBy(x => x.Value).ToDictionary(x => x.Key, x => x.Value);
        return CalcProduct(sortedDictionary);
    }

    private Dictionary<int, int> CountNumbers()
    {
        var dictionary = new Dictionary<int, int>();

        foreach (var number in Input)
        {
            dictionary[number] = dictionary.GetValueOrDefault(number) + 1;
        }

        return dictionary;
    }

    private int CalcProduct(Dictionary<int, int> dictionary)
    {
        var product = 1;

        for (int i = 0; i < 3; i++)
        {
            product *= dictionary.Keys.ElementAt(i);
        }

        return product;
    }
}
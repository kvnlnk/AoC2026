using AoC2026.Common;

namespace AoC2026.Day03;

public class Solver : ISolver
{
    private List<string> Input { get; }

    private readonly Grid<char> _grid;

    private const char Tree = '#';

    public Solver(List<string> input)
    {
        Input = input;
        _grid = new Grid<char>(input.Count, input[0].Length);

        for (var i = 0; i < input.Count; i++)
        {
            for (var j = 0; j < input[0].Length; j++)
            {
                _grid[i, j] = input[i][j];
            }
        }
    }

    public int SolveOne()
    {
        var count = 0;
        for (var i = 0; i < _grid.Rows; i++)
        {
            for (var j = 0; j < _grid.Cols; j++)
            {
                if (_grid[i, j] == Tree)
                {
                    for (var k = 0; k < _grid.Cols; k++)
                    {
                        if (_grid[i, k] == Tree)
                        {
                            var distance = k - j;

                            if (distance > 0 && i + distance < _grid.Rows && j + distance < _grid.Cols)
                            {
                                if (_grid[i + distance, j] == Tree && _grid[i + distance, j + distance] == Tree)
                                {
                                    count++;
                                }
                            }
                        }
                    }
                }
            }
        }


        return count;
    }

    public int SolveTwo()
    {
        throw new NotImplementedException();
    }
}
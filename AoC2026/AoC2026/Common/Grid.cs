namespace AoC2026.Day03;

public class Grid<T>(int rows, int cols)
{
    private readonly T[,] _storage = new T[rows, cols];

    public int Rows => _storage.GetLength(0);
    public int Cols => _storage.GetLength(1);

    public T this[int row, int col]
    {
        get => _storage[row, col];
        set => _storage[row, col] = value;
    }

    public void Print()
    {
        for (var i = 0; i < Rows; i++)
        {
            Console.WriteLine();
            for (var j = 0; j < Cols; j++)
            {
                Console.Write($"{_storage[i, j]} ");
            }
        }

        Console.WriteLine();
    }

    public void Clear()
    {
        Array.Clear(_storage);
    }
}
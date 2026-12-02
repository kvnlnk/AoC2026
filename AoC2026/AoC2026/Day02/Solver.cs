using AoC2026.Common;

namespace AoC2026.Day02;

public class Solver : ISolver
{
    private List<string> Input { get; }

    private readonly Dictionary<char, int> _waypointMatrixPos = new()
    {
        { 'r', 0 },
        { 'o', 1 },
        { 'y', 2 },
        { 'g', 3 },
        { 'b', 4 },
        { 'v', 5 },
    };

    private readonly List<List<int>> _waypointMatrix =
    [
        [6, 1, 2, 3, 4, 5],
        [5, 6, 1, 2, 3, 4],
        [4, 5, 6, 1, 2, 3],
        [3, 4, 5, 6, 1, 2],
        [2, 3, 4, 5, 6, 1],
        [1, 2, 3, 4, 5, 6]
    ];

    /*
     *   r o y g b v
     * r
     * o
     * y
     * g
     * b
     * v
     */


    public Solver(List<string> input)
    {
        Input = input;
    }


    public int SolveOne()
    {
        var waypoints = Input[0].ToCharArray();
        var totalDistance = 0;
        var currentPosition = 'r';

        foreach (var waypoint in waypoints)
        {
            var distance = _waypointMatrix[_waypointMatrixPos[currentPosition]][_waypointMatrixPos[waypoint]];
            totalDistance += distance;
            currentPosition = waypoint;
        }

        return totalDistance;
    }

    public int SolveTwo()
    {
        throw new NotImplementedException();
    }
}
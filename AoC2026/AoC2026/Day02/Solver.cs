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
        var waypoints = Input[0].ToCharArray().ToList();
        const char startPosition = 'r'; 
        return CalcTotalDistance(waypoints, startPosition);
    }

    public int SolveTwo()
    {
        var waypoints = Input[0].ToCharArray().ToList();
        var newOrder = new List<char>();
        const char startPosition = 'r';
        var currentPosition = startPosition;

        while (waypoints.Count > 0)
        {
            foreach (var waypoint in waypoints.ToList().Where(waypoint => currentPosition == waypoint))
            {
                newOrder.Add(waypoint);
                currentPosition = waypoint;
                waypoints.Remove(waypoint);
            }

            var uniques = waypoints.Distinct().ToList();
            var nextPosition = currentPosition;
            var highestDist = 0;
            foreach (var uniqueWaypoint in uniques)
            {
                var distance = _waypointMatrix[_waypointMatrixPos[currentPosition]][_waypointMatrixPos[uniqueWaypoint]];

                if (distance > highestDist)
                {
                    highestDist = distance;
                    nextPosition = uniqueWaypoint;
                }
            }

            currentPosition = nextPosition;
        }

        return CalcTotalDistance(newOrder, startPosition);
    }

    private int CalcTotalDistance(List<char> waypoints, char currentPosition)
    {
        var totalDistance = 0;

        foreach (var waypoint in waypoints)
        {
            var distance = _waypointMatrix[_waypointMatrixPos[currentPosition]][_waypointMatrixPos[waypoint]];
            totalDistance += distance;
            currentPosition = waypoint;
        }

        return totalDistance;
    }
}
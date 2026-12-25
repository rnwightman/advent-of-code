using System.Diagnostics;

namespace AdventOfCode.Y2026.Days;

public class Day02 : IDay
{
    static readonly char[] Waypoints = "roygbv".ToCharArray();
    static readonly int WaypointsLength = Waypoints.Length;

    static char WaypointAt(int distance) {
        var offset = distance % WaypointsLength;
        return Waypoints[offset];
    }

    public string Part1(string input)
    {
        var distance = 0;
        foreach (var target in input.Trim()) {
            Debug.Assert(Waypoints.Contains(target), $"Invalid waypoint '{target}'");

            char current;
            do
            {
                distance++;
                current = WaypointAt(distance);
            } while (current != target);
        }

        return distance.ToString();
    }

    public string Part2(string input)
    {
        return "WIP";
    }
}
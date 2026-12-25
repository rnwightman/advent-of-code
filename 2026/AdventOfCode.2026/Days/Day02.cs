using System.Diagnostics;
using System.Text;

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
        var prioritizedInput = Prioritize(input);
        var distance = 0;
        foreach (var target in prioritizedInput) {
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

    /// <summary>
    /// Prioritize the input to maximize distance travelled
    /// </summary>
    public static string Prioritize(string input)
    {
        var prioritizedWaypoints = "rvbgyo".ToCharArray();

        var sb = new StringBuilder();
        foreach (var w in prioritizedWaypoints)
        {
            foreach (var i in input)
            {
                if (w != i) continue;

                sb.Append(i);
            }
        }

        return sb.ToString();
    }
}
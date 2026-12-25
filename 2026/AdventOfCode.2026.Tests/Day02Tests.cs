using AdventOfCode.Y2026.Days;

namespace AdventOfCode.Y2026.Tests;

public class Day02Tests {

    private readonly Day02 _day = new();

    [Theory]
    [InlineData("obbvb", "16")]
    [InlineData("roygbv", "11")]
    [InlineData("vbgyor", "30")]
    [InlineData("vvvvvv", "35")]
    public void Part1(string input, string expected)
        => Assert.Equal(expected, _day.Part1(input));

    [Theory]
    [InlineData("rybryb", "rrbbyy")]
    [InlineData("vrvbvg", "rvvvbg")]
    public void Prioritize(string input, string expected)
        => Assert.Equal(expected, Day02.Prioritize(input));

    [Theory]
    [InlineData("rybryb", "32")]
    public void Part2(string input, string expected)
        => Assert.Equal(expected, _day.Part2(input));
}
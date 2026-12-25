using AdventOfCode.Y2026.Days;

namespace AdventOfCode.Y2026.Tests;

public class Day02Tests {

    [Theory]
    [InlineData("obbvb", "16")]
    [InlineData("roygbv", "11")]
    [InlineData("vbgyor", "30")]
    [InlineData("vvvvvv", "35")]
    public void Part1(string input, string expected){
        var day = new Day02();

        var actual = day.Part1(input);

        Assert.Equal(expected, actual);
    }
}
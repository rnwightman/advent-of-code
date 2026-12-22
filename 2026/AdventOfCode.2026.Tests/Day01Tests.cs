using AdventOfCode.Y2026.Days;

namespace AdventOfCode.Y2026.Tests;

public class Day01Tests
{
    private const string Sample = """
                          57
                          57
                          55
                          57
                          76
                          78
                          57
                          45
                          43
                          78
                          43
                          76
                          43
                          78
                          57
                          45
                          57
                          76
                          43
                          43
                          76
                          """;

    [Theory]
    [InlineData(Sample, "186276")]
    public void Part1(string input, string expected)
    {
        // Given
        var day = new Day01();

        // When
        var actual = day.Part1(input);

        // Then
        Assert.Equal(expected, actual);
    }


    [Theory]
    [InlineData(Sample, "193050")]
    public void Part2(string input, string expected)
    {
        // Given
        var day = new Day01();

        // When
        var actual = day.Part2(input);

        // Then
        Assert.Equal(expected, actual);
    }

}
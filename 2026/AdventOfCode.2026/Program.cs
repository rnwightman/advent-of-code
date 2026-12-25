using AdventOfCode.Y2026.Days;

if (args.Length < 2 || !int.TryParse(args[0], out int dayNumber))
{
    Console.Error.WriteLine("Usage: dotnet run -- <day> <input-file>");
    return;
}

IDay day = dayNumber switch
{
    1 => new Day01(),
    2 => new Day02(),

    _ => throw new NotImplementedException($"Day {dayNumber} has not been implemented.")
};

var input = File.ReadAllText(args[1]);
Console.WriteLine($"Day {dayNumber:00} Part 1: {day.Part1(input)}");
Console.WriteLine($"Day {dayNumber:00} Part 2: {day.Part2(input)}");
namespace AdventOfCode.Y2026.Days;

public class Day01 : IDay
{
    public string Part1(string input)
    {
        var countById = FrequencyOfIDs(ParseIDs(input));

        var topIDs = countById.OrderByDescending(p => p.Value).Select(p => p.Key).Take(3);
        var product = topIDs.Aggregate(1, (p, v) => p * v);

        return product.ToString();
    }

    public string Part2(string input)
    {
        var countById = FrequencyOfIDs(ParseIDs(input));
        var rarestIDs = countById.OrderBy(p => p.Value).Select(p => p.Key).Take(3);

        var product = rarestIDs.Aggregate(1, (p, v) => p * v);

        return product.ToString();
    }

    Dictionary<int, int> FrequencyOfIDs(IEnumerable<int> ids)
    {
        var countById = new Dictionary<int, int>();
        foreach (var id in ids)
        {
            var count = countById.GetValueOrDefault(id, 0);
            countById[id] = count + 1;
        }

        return countById;
    }

    IEnumerable<int> ParseIDs(string input)
    {
        var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var line in lines)
        {
            var id = int.Parse(line);
            yield return id;
        }
    }
}
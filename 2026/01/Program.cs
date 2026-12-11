var frequencyById = new Dictionary<int, int>();

// Read all ines from the console until the end of input (Ctrl+Z on Windows, Ctrl+D on Unix)
// Each line is expected to contain a single integer ID. The program counts the frequency of each ID and stores it in a dictionary. 

while (true)
{
    var line = Console.ReadLine();
    if (line == null) break; // End of input

    if (int.TryParse(line, out int id))
    {
        if (frequencyById.TryGetValue(id, out int value))
        {
            frequencyById[id] = ++value;
        }
        else
        {
            frequencyById[id] = 1;
        }
    }
    else
    {
        Console.WriteLine($"Invalid input: {line}. Please enter a valid integer ID.");
    }
}

// Output the 3 most frequent IDs and their counts
var top3 = frequencyById.OrderByDescending(kvp => kvp.Value).Take(3);
Console.WriteLine("Top 3 most frequent IDs:");
foreach (var kvp in top3)
{
    Console.WriteLine($"ID: {kvp.Key}, Count: {kvp.Value}");
}

var productOfTop3 = top3.Aggregate(1, (acc, kvp) => acc * kvp.Key);
Console.WriteLine($"Product of the top 3 IDs: {productOfTop3}");

// Output the 3 least frequent IDs and their counts
var bottom3 = frequencyById.OrderBy(kvp => kvp.Value).Take(3);
Console.WriteLine("Bottom 3 least frequent IDs:");
foreach (var kvp in bottom3)
{
    Console.WriteLine($"ID: {kvp.Key}, Count: {kvp.Value}");
}
var productOfBottom3 = bottom3.Aggregate(1, (acc, kvp) => acc * kvp.Key);
Console.WriteLine($"Product of the bottom 3 IDs: {productOfBottom3}");

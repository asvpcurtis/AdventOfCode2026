namespace AdventOfCode;

public static class Day1
{
    public static int Part1(string[] input)
    {
        var map = Utilities.FrequencyMap<string>(input);
        return MultiplyLines(Top3(map));
    }

    public static int Part2(string[] input)
    {
        var map = Utilities.FrequencyMap<string>(input);
        return MultiplyLines(Bottom3(map));
    }
    
    private static int MultiplyLines(string[] lines)
    {
        if (lines.Length == 0)
        {
            throw new ArgumentException("At least one line is required");
        }

        int product = 1;
        foreach (var line in lines)
        {
            if (int.TryParse(line, out var num))
            {
                product *= num;
            }
            else
            {
                throw new ArgumentException("could not parse: " + line);
            }
        }
        return product;
    }
    private static string[] Top3(Dictionary<string, int> map)
    {
        return map.Keys.OrderByDescending(line => map[line]).Take(3).ToArray();
    }

    private static string[] Bottom3(Dictionary<string, int> map)
    {
        return map.Keys.OrderBy(line => map[line]).Take(3).ToArray();
    }
}
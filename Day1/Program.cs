namespace Day1;

class Program
{
    static void Main(string[] args)
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "input.txt"
        );

        var input = File.ReadLines(path);

        var map = FrequencyMap(input);
        var top3 = Top3(map);
        var bottom3 = Bottom3(map);
        
        Console.WriteLine("part 1: " + MultiplyLines(top3));
        Console.WriteLine("part 2: " + MultiplyLines(bottom3));
    }

    static Dictionary<string, int> FrequencyMap(IEnumerable<string> input)
    {
        var map = new Dictionary<string, int>();
        foreach (var line in input)
        {
            if (!map.TryAdd(line, 1))
            {
                map[line]++;
            }
        }
        return map;
    }

    static int MultiplyLines(string[] lines)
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
    static string[] Top3(Dictionary<string, int> map)
    {
        return map.Keys.OrderByDescending(line => map[line]).Take(3).ToArray();
    }

    static string[] Bottom3(Dictionary<string, int> map)
    {
        return map.Keys.OrderBy(line => map[line]).Take(3).ToArray();
    }
}
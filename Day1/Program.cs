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

        Console.WriteLine(solution(input));
        
    }

    static int solution(IEnumerable<string> input)
    {
        var map = new Dictionary<string, int>();
        foreach (var line in input)
        {
            if (map.ContainsKey(line))
            {
               map[line]++; 
            }
            else
            {
                map.Add(line, 1);
            }
        }

        var top3 = map.Keys.OrderByDescending(line => map[line]).Take(3).ToArray();
        if (
            int.TryParse(top3[0], out var a) &&
            int.TryParse(top3[1], out var b) &&
            int.TryParse(top3[2], out var c))
        {
            return a*b*c;
        }

        return -1;
    }
}
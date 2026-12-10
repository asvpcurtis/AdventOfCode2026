namespace AdventOfCode;

public static class Day2
{
    private static List<char> colours = [ 'r', 'o', 'y', 'g', 'b', 'v' ];
    private static Dictionary<(char, char), int> lookupTable()
    {
        var map = new Dictionary<(char, char), int>();
        
        for (int i = 0; i < colours.Count; i++)
        {
            for (int j = 0; j < colours.Count; j++)
            {
                int distance = (6 + j - i) % 6;
                if (distance == 0)
                {
                    distance = 6;
                }

                map.Add((colours[i], colours[j]), distance);
            }
        }
        return map;
    }

    public static int Part1(string input)
    {
        var map = lookupTable();
        var stops = input.ToCharArray();
        var curr = 'r';
        var count = 0;

        foreach (var next in stops)
        {
            count += map[(curr, next)];
            curr = next;
        }

        return count;
    }

    public static int Part2(string input)
    {
        var map = Utilities.FrequencyMap(input.ToCharArray(),colours);
        var total = 0;
        var adjustment = 0;
        for (var i = 0; i < colours.Count; i++)
        {
            var colour = colours[i];
            total += map[colour] * 6;
            if (map[colour] > 0)
            {
                adjustment = i;
            }
        }
        total -= adjustment;
        
        return total;
    }
}
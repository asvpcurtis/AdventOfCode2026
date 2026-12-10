namespace AdventOfCode;

public static class Day4
{
    public static int Part1(string[] input)
    {
        var sum = 0;
        foreach (var line in input)
        {
            sum += MinPattern(line);
        }
        return sum;
    }

    private static bool testPatternLength(string line, int pl)
    {
        for (var pi = 0; pi < pl; pi++)
        {
            var test = line[pi];
            for (var i = pi + pl; i < line.Length; i+=pl)
            {
                if (test == '?')
                {
                    test = line[i];
                    continue;
                }
                if (line[i] != test && line[i] != '?')
                {
                    return false;
                }
            }
        }
        return true;
    }

    private static int MinPattern(string line)
    {
        for (var pl = 1; pl <= line.Length; pl++)
        {
            if (testPatternLength(line, pl))
            {
                return pl;
            }
        }

        return -1;
    }

    

    public static int Part2(string[] input)
    {
        var concat = "";
        foreach (var line in input)
        {
            concat += line;
        }
        return MinPattern(concat);
    }
}
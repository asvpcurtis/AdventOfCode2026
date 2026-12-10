namespace AdventOfCode;

public static class Utilities
{
    
    public static Dictionary<T, int> FrequencyMap<T>(IEnumerable<T> list, IEnumerable<T> initialized) where T : notnull
    {
        var map = new Dictionary<T, int>();
        foreach (var value in initialized)
        {
            map.TryAdd(value, 0);
        }
        foreach (var value in list)
        {
            if (!map.TryAdd(value, 1))
            {
                map[value]++;
            }
        }
        return map;
    }
    public static Dictionary<T, int> FrequencyMap<T>(IEnumerable<T> list) where T : notnull
    {
        var map = new Dictionary<T, int>();
        foreach (var value in list)
        {
            if (!map.TryAdd(value, 1))
            {
                map[value]++;
            }
        }
        return map;
    }
}
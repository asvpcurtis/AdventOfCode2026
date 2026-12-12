namespace AdventOfCode;

public static class Day5
{
    public static int Part1(string input)
    {
        var buttons = input.Split(' ')
            .Distinct()
            .Select(ButtonFactory.Parse)
            .ToList();
        var set = new HashSet<string> { "0" };
        set = ApplyMap(set, buttons);
        set = ApplyMap(set, buttons);
        set = ApplyMap(set, buttons);
        return set.Select(int.Parse).Sum();
    }

    public static int Part2(string input)
    {
        var buttons = input.Split(' ')
            .Distinct()
            .Select(ButtonFactory.Parse)
            .ToList();
        var set = new HashSet<string> { "0" };
        var setCount = 0;
        while (set.Count != setCount)
        {
            setCount = set.Count;
            set = ApplyAddNew(set, buttons);
        }
        return set.Select(int.Parse).Sum();
    }

    private static HashSet<string> ApplyAddNew(HashSet<string> input, List<IButton> buttons)
    {
        var output = new HashSet<string>(input);
        foreach (var button in buttons)
        {
            foreach (var element in input)
            {
                var value = button.Apply(element);
                if (value.Length <= 4)
                {
                    output.Add(value);
                }
            }
        }

        return output;
    }
    private static HashSet<string> ApplyMap(HashSet<string> input, List<IButton> buttons)
    {
        var output = new HashSet<string>();
        foreach (var button in buttons)
        {
            foreach (var element in input)
            {
                output.Add(button.Apply(element));
            }
        }
        return output;
    }
}

public interface IButton
{
    string Apply(string input);
}

public static class ButtonFactory
{
    public static IButton Parse(string input)
    {
        input = input.Substring(1, input.Length - 2);
        if (input.Contains("bksp"))
        {
            return new BkspButton();
        }
        if (input.Contains("oct"))
        {
            return new OctButton();
        }
        if (input.Contains('*'))
        {
            var multiplier = int.Parse(input.Substring(1));
            return  new MultButton(multiplier);
        }
        if (input.Contains('/'))
        {
            var divisor = int.Parse(input.Substring(1));
            return  new DivButton(divisor);
        }
        if (input.Contains("->"))
        {
            var split = input.Split("->");
            return new ReplaceButton(split[0], split[1]);
        }
        return new AppendButton(input);
    }
}
public class BkspButton : IButton
{
    public string Apply(string input)
    {
        return input.Length == 1 ? "0" : input.Substring(0,input.Length - 1);
    }
}
public class DivButton(int divisor) : IButton
{
    public string Apply(string input)
    {
        var value = int.Parse(input) / divisor;
        return value.ToString();
    }
}
public class MultButton(int multiplier) : IButton
{
    public string Apply(string input)
    {
        var value = int.Parse(input) * multiplier;
        return value.ToString();
    }
}
public class OctButton : IButton
{
    public string Apply(string input)
    {
        if (input.Equals("0"))
        {
            return "0";
        }
        var dec = int.Parse(input);
        var oct = "";
        while (dec > 0)
        {
            var remainder = dec % 8;
            dec /= 8;
            oct = remainder + oct;
        }
        return oct;
    }
}
public class ReplaceButton(string oldValue, string newValue) : IButton
{
    public string Apply(string input)
    {
        return input.Replace(oldValue, newValue);
    }
}
public class AppendButton(string value) : IButton
{
    public string Apply(string input)
    {
        if (input.Equals("0"))
        {
            return value;
        }
        return input + value;
    }
}
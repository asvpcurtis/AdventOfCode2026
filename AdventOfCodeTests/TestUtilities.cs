namespace AdventOfCodeTests;

public static class TestUtilities
{
    public static string[] ReadInput(string filename)
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            filename
        );
        
        return File.ReadAllLines(path);
    }
}
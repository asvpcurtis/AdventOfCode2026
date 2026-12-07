namespace AdventOfCodeTests;

public class TestUtilities
{
    public static string[] ReadInput(string filename)
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            filename
        );
        
        return File.ReadAllLines(path);
    }
}
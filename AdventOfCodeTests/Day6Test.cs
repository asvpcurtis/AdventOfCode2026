using AdventOfCode;

namespace AdventOfCodeTests;

public class Day6Test
{
    [Theory]
    [InlineData("Inputs/Day6/sample.txt", "6")]
    [InlineData("Inputs/Day6/input.txt", "596")]
    public void Part1Test(string filename, string expected)
    {
        var input = TestUtilities.ReadInput(filename);
        Assert.Equal(expected, Day6.Part1(input));
    }
    
    [Theory]
    [InlineData("Inputs/Day6/input.txt")]
    public void Part2Test(string filename)
    {
        var input = TestUtilities.ReadInput(filename);
        Assert.Equal((46,58), Day6.Part2(input));
    }
}
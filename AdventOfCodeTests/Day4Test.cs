using AdventOfCode;

namespace AdventOfCodeTests;

public class Day4Test
{
    [Theory]
    [InlineData("Inputs/Day4/sample1a.txt", 16)]
    [InlineData("Inputs/Day4/input.txt", 7862)]
    public void Part1Test(string filename, int expected)
    {
        var input = TestUtilities.ReadInput(filename);
        Assert.Equal(expected, Day4.Part1(input));
    }
    
    [Theory]
    [InlineData("Inputs/Day4/sample2a.txt", 16)]
    [InlineData("Inputs/Day4/input.txt", 1749)]
    public void Part2Test(string filename, int expected)
    {
        var input = TestUtilities.ReadInput(filename);
        Assert.Equal(expected, Day4.Part2(input));
    }
}
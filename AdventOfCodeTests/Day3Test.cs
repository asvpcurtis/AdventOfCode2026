using AdventOfCode;

namespace AdventOfCodeTests;

public class Day3Test
{
    [Theory]
    [InlineData("Inputs/Day3/sample1a.txt", 1)]
    [InlineData("Inputs/Day3/sample1d.txt", 1)]
    [InlineData("Inputs/Day3/sample1j.txt", 30)]
    [InlineData("Inputs/Day3/input.txt", 336)]
    public void Part1Test(string filename, int expected)
    {
        var input = TestUtilities.ReadInput(filename);
        Assert.Equal(expected, Day3.Part1(input));
    }
    
    [Theory]
    [InlineData("Inputs/Day3/sample1a.txt", 1)]
    [InlineData("Inputs/Day3/sample2b.txt", 1)]
    [InlineData("Inputs/Day3/sample2h.txt", 196)]
    [InlineData("Inputs/Day3/input.txt", 1548)]
    public void Part2Test(string filename, int expected)
    {
        var input = TestUtilities.ReadInput(filename);
        Assert.Equal(expected, Day3.Part2(input));
    }
}
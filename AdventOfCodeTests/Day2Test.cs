using AdventOfCode;

namespace AdventOfCodeTests;

public class Day2Test
{
    [Theory]
    [InlineData("Inputs/Day2/input.txt", 3937)]
    public void Part1Test(string filename, int expected)
    {
        var input = TestUtilities.ReadInput(filename);
        Assert.Equal(expected, Day2.Part1(input[0]));
    }
    
    [Theory]
    [InlineData("Inputs/Day2/input.txt", 6397)]
    public void Part2Test(string filename, int expected)
    {
        var input = TestUtilities.ReadInput(filename);
        Assert.Equal(expected, Day2.Part2(input[0]));
    }
    
    
}
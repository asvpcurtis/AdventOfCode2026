using AdventOfCode;
namespace AdventOfCodeTests;

public class Day1Test
{
    [Theory]
    [InlineData("Inputs/Day1/input.txt", 689672100)]
    public void Part1Test(string filename, int expected)
    {
        var input = TestUtilities.ReadInput(filename);
        Assert.Equal(expected, Day1.Part1(input));
    }
    
    [Theory]
    [InlineData("Inputs/Day1/input.txt", 157068288)]
    public void Part2Test(string filename, int expected)
    {
        var input = TestUtilities.ReadInput(filename);
        Assert.Equal(expected, Day1.Part2(input));
    }
}
using AdventOfCode;

namespace AdventOfCodeTests;

public class Day5Test
{
    [Fact]
    public void ButtonTest()
    {
        Assert.Equal("8908", new AppendButton("8").Apply("890"));
        Assert.Equal("89", new BkspButton().Apply("890"));
        Assert.Equal("1572", new OctButton().Apply("890"));
    }
    [Theory]
    [InlineData("Inputs/Day5/sample.txt", 4268)]
    [InlineData("Inputs/Day5/input.txt", 21660)]
    public void Part1Test(string filename, int expected)
    {
        var input = TestUtilities.ReadInput(filename);
        Assert.Equal(expected, Day5.Part1(input[0]));
    }
    
    [Theory]
    [InlineData("Inputs/Day5/input.txt", 41762945)]
    public void Part2Test(string filename, int expected)
    {
        var input = TestUtilities.ReadInput(filename);
        Assert.Equal(expected, Day5.Part2(input[0]));
    }
}
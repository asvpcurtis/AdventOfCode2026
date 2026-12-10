namespace AdventOfCode;

public static class Day3
{
    private class TreeGrid
    {
        public int Width { get; }
        public int Height { get; }
        private bool[,] _grid;
        public TreeGrid(string[] input)
        {
            Width = input[0].Length;
            Height = input.Length;
            _grid = new bool[Width, Height];
            for (var x = 0; x < Width; x++)
            {
                for (var y = 0; y < Height; y++)
                {
                    _grid[x, y] = input[y][x] == '#';
                }
            }
        }

        public bool Test(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
            {
                return false;
            }
            return _grid[x, y];
        }
    }

    public static int Part1(string[] input)
    {
        var grid = new TreeGrid(input);

        var count = 0;
        for (var x1 = 0; x1 < grid.Width; x1++)
        {
            for (var y1 = 0; y1 < grid.Height; y1++)
            {
                for (var d = 1; x1 + d < grid.Width && y1 + d < grid.Height; d++)
                {
                    var x2 = x1 + d;
                    var y2 = y1 + d;
                    if (grid.Test(x1, y1) && 
                        grid.Test(x2, y2) && 
                        grid.Test(x1, y2) && 
                        grid.Test(x2, y1))
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }



    public static int Part2(string[] input)
    {
        var grid = new TreeGrid(input);

        var count = 0;
        for (var x1 = 0; x1 < grid.Width; x1++)
        {
            for (var y1 = 0; y1 < grid.Height; y1++)
            {
                for (var x2 = x1 + 1; x2 < grid.Width; x2++)
                {
                    for (var y2 = y1; y2 < grid.Height; y2++)
                    {
                        var dx = x2 - x1;
                        var dy = y2 - y1;
                        var x3 = x2 - dy;
                        var y3 = y2 + dx;
                        var x4 = x3 - dx;
                        var y4 = y3 - dy;
                        if (grid.Test(x1, y1) && 
                            grid.Test(x2, y2) && 
                            grid.Test(x3, y3) && 
                            grid.Test(x4, y4))
                        {
                            count++;
                        }
                    }
                }
            }
        }

        return count;
    }
}
        
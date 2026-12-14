namespace leetcode_sharp;

// 2088. Count Fertile Pyramids in a Land
// https://leetcode.com/problems/count-fertile-pyramids-in-a-land
public class S02088
{
    public int CountPyramids(int[][] grid)
    {
        var copy = grid.Select(row => (int[])row.Clone()).ToArray();
        var result = Count(copy);

        Array.Reverse(grid);
        result += Count(grid);

        return result;
    }

    private static int Count(int[][] grid)
    {
        var n = grid.Length;
        var m = grid[0].Length;
        var count = 0;

        for (var i = 1; i < n; i++)
        {
            for (var j = 1; j < m - 1; j++)
            {
                if (grid[i][j] != 0 && grid[i - 1][j] != 0)
                {
                    grid[i][j] = Math.Min(grid[i - 1][j - 1], grid[i - 1][j + 1]) + 1;
                    count += grid[i][j] - 1;
                }
            }
        }

        return count;
    }
}
public class Solution 
{
    int MaxArea = 0;
    int CurrentArea = 0;

    private void MaxAreaOfIsland(int[][] grid, int row, int col)
    {
        if(row < 0 || col < 0 || row >= grid.Length || col >= grid[row].Length)
            return;

        if(grid[row][col] == 0)
            return;

        grid[row][col] = 0;

        CurrentArea++;

        MaxAreaOfIsland(grid, row - 1, col);
        MaxAreaOfIsland(grid, row + 1, col);
        MaxAreaOfIsland(grid, row, col - 1);
        MaxAreaOfIsland(grid, row, col + 1);

        MaxArea = Math.Max(CurrentArea, MaxArea);
    }

    public int MaxAreaOfIsland(int[][] grid)
    {
        for(int row = 0; row < grid.Length; row++)
        {
            for(int col = 0; col < grid[row].Length; col++)
            {
                if(grid[row][col] == 1)
                {
                    MaxAreaOfIsland(grid, row, col);
                    CurrentArea = 0;
                }
            }
        }

        return MaxArea;
    }
}
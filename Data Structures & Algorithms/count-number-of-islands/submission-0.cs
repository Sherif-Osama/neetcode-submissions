public class Solution
{
    private void CoverLands(char[][] grid, int row, int column)
    {
        if(row < 0 || column < 0 || column >= grid[0].Length || row >= grid.Length)
            return;

        if(grid[row][column] == '0')
            return;

        grid[row][column] = '0';

        CoverLands(grid, row + 1, column);
        CoverLands(grid, row - 1, column);
        CoverLands(grid, row, column + 1);
        CoverLands(grid, row, column - 1);
    }

    public int NumIslands(char[][] grid)
    {
        int Count = 0;
        for(int row = 0; row < grid.Length; row++)
        {
            for(int column = 0; column < grid[0].Length; column++)
            {
                if(grid[row][column] == '1')
                {
                    Count++;
                    CoverLands(grid, row, column);
                }
            }
        }

        return Count;
    }
}

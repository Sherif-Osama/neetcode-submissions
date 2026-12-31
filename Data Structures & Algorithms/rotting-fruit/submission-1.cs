public class Solution {
    public int OrangesRotting(int[][] grid) {
        var rottenFruit = new Queue<(int row, int col)>();
        int freshFruit = 0;
        int minutes = 0;

        for (int row = 0; row < grid.Length; row++) {
            for (int col = 0; col < grid[row].Length; col++) {
                if (grid[row][col] == 2)
                    rottenFruit.Enqueue((row, col));
                else if (grid[row][col] == 1)
                    freshFruit++;
            }
        }

        int[][] directions = { new int[] { -1, 0 }, new int[] { 1, 0 }, new int[] { 0, -1 },
                               new int[] { 0, 1 } };

        while (rottenFruit.Count > 0 && freshFruit > 0)
        {
            int rotting = rottenFruit.Count;

            for(int i = 0; i < rotting; i++)
            {
                var (row, col) = rottenFruit.Dequeue();
                foreach (var direction in directions) {
                    int currentRow = row + direction[0];
                    int currentCol = col + direction[1];

                    if (currentRow < 0 || currentCol < 0 || currentRow >= grid.Length ||
                        currentCol >= grid[currentRow].Length)
                        continue;
                    
                    if(grid[currentRow][currentCol] != 1)
                        continue;

                    grid[currentRow][currentCol] = 2;
                    rottenFruit.Enqueue((currentRow,currentCol));
                    freshFruit--;
                }
        }
            if(rottenFruit.Count > 0)
                minutes++;
        }

        if(freshFruit > 0)
            return - 1;

        return minutes;
    }
}

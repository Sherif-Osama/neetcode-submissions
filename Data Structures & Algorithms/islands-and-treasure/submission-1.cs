public class Solution {
    private int INF = 2147483647;
    public void islandsAndTreasure(int[][] grid) {
        var treasures = new Queue<(int row, int col)>();

        for (int row = 0; row < grid.Length; row++) {
            for (int col = 0; col < grid[row].Length; col++) {
                if (grid[row][col] == 0)
                    treasures.Enqueue((row, col));
            }
        }

        int[][] directions = { new[] { -1, 0 }, new[] { 1, 0 }, new[] { 0, -1 }, new[] { 0, 1 } };

        while (treasures.Count > 0) {
            var (row, col) = treasures.Dequeue();

            foreach (var direction in directions) {
                int currentRow = row + direction[0];
                int currentCol = col + direction[1];

                if (currentRow < 0 || currentCol < 0 || currentRow >= grid.Length ||
                    currentCol >= grid[currentRow].Length)
                    continue;

                if (grid[currentRow][currentCol] != INF)
                    continue;

                grid[currentRow][currentCol] = grid[row][col] + 1;

                treasures.Enqueue((currentRow, currentCol));
            }
        }
    }
}

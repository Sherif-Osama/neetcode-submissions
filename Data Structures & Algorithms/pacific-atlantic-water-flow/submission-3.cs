public class Solution {
    public List<List<int>> PacificAtlantic(int[][] heights) {
        var pacificQueue = new Queue<(int row, int col)>();
        var atlanticQueue = new Queue<(int row, int col)>();
        bool[,] pacificVisited = new bool[heights.Length, heights[0].Length];
        bool[,] atlanticVisited = new bool[heights.Length, heights[0].Length];
        var result = new List<List<int>>();

        for (int col = 0; col < heights[0].Length; col++) {
            pacificQueue.Enqueue((0, col));
            pacificVisited[0, col] = true;
        }

        for (int row = 1; row < heights.Length; row++) {
            pacificQueue.Enqueue((row, 0));
            pacificVisited[row,0] = true;
        }

        for (int col = 0; col < heights[0].Length; col++) {
            atlanticQueue.Enqueue((heights.Length - 1, col));
            atlanticVisited[heights.Length - 1, col] = true;
        }

        for (int row = 0; row < heights.Length - 1; row++) {
            atlanticQueue.Enqueue((row, heights[0].Length - 1));
            atlanticVisited[row, heights[0].Length - 1] = true;
        }

        int[][] directions = {
            new int[] { -1, 0 },
            new int[] { 1, 0 },
            new int[] { 0, -1 },
            new int[] { 0, 1 },
        };

        while (pacificQueue.Count > 0) {
            var (row, col) = pacificQueue.Dequeue();

            foreach (var direction in directions) {
                int currentRow = row + direction[0];
                int currentCol = col + direction[1];

                if (currentRow < 0 || currentCol < 0 || currentRow >= heights.Length ||
                    currentCol >= heights[currentRow].Length)
                    continue;

                if (pacificVisited[currentRow, currentCol])
                    continue;

                if (heights[currentRow][currentCol] >= heights[row][col]) {
                    pacificQueue.Enqueue((currentRow, currentCol));
                    pacificVisited[currentRow, currentCol] = true;
                }
            }
        }

        while (atlanticQueue.Count > 0) {
            var (row, col) = atlanticQueue.Dequeue();

            if (pacificVisited[row, col])
                result.Add(new List<int> { row, col });

            foreach (var direction in directions) {
                int currentRow = row + direction[0];
                int currentCol = col + direction[1];

                if (currentRow < 0 || currentCol < 0 || currentRow >= heights.Length ||
                    currentCol >= heights[currentRow].Length)
                    continue;

                if (atlanticVisited[currentRow, currentCol])
                    continue;

                if (heights[currentRow][currentCol] >= heights[row][col]) {
                    atlanticQueue.Enqueue((currentRow, currentCol));
                    atlanticVisited[currentRow, currentCol] = true;
                }
            }
        }

        return result;
    }
}

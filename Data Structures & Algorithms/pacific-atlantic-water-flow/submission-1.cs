public class Solution 
{
    public List<List<int>> PacificAtlantic(int[][] heights)
    {
        var pacificQueue = new Queue<(int row, int col)>();
        var atlanticQueue = new Queue<(int row, int col)>();
        var pacificVisited = new HashSet<(int row, int col)>();
        var atlanticVisited = new HashSet<(int row, int col)>();
        var result = new List<List<int>>();

        for (int col = 0; col < heights[0].Length; col++)
        {
            pacificQueue.Enqueue((0, col));
            pacificVisited.Add((0, col));
        }

        for (int row = 1; row < heights.Length; row++)
        {
            pacificQueue.Enqueue((row, 0));
            pacificVisited.Add((row, 0));
        }

        for (int col = 0; col < heights[0].Length; col++)
        {
            atlanticQueue.Enqueue((heights.Length - 1, col));
            atlanticVisited.Add((heights.Length - 1, col));
        }

        for (int row = 0; row < heights.Length - 1; row++)
        {
            atlanticQueue.Enqueue((row, heights[0].Length - 1));
             atlanticVisited.Add((row, heights[0].Length - 1));
        }
        
        int[][] directions = {
            new int[] { -1, 0 },
            new int[] { 1, 0 },
            new int[] { 0, -1 },
            new int[] { 0, 1 },
        };

        while (pacificQueue.Count > 0)
        {
            var (row, col) = pacificQueue.Dequeue();

            foreach (var direction in directions) {
                int currentRow = row + direction[0];
                int currentCol = col + direction[1];

                if (currentRow < 0 || currentCol < 0 || currentRow >= heights.Length ||
                    currentCol >= heights[currentRow].Length)
                    continue;

                if(pacificVisited.Contains((currentRow, currentCol)))
                    continue;
                
                if(heights[currentRow][currentCol] >= heights[row][col])
                {
                    pacificQueue.Enqueue((currentRow, currentCol));
                    pacificVisited.Add((currentRow,currentCol));
                }
            }
        }

        while (atlanticQueue.Count > 0)
        {
            var (row, col) = atlanticQueue.Dequeue();

            foreach (var direction in directions) {
                int currentRow = row + direction[0];
                int currentCol = col + direction[1];

                if (currentRow < 0 || currentCol < 0 || currentRow >= heights.Length ||
                    currentCol >= heights[currentRow].Length)
                    continue;
                
                if(atlanticVisited.Contains((currentRow, currentCol)))
                    continue;

                if(heights[currentRow][currentCol] >= heights[row][col])
                {
                    atlanticQueue.Enqueue((currentRow, currentCol));
                    atlanticVisited.Add((currentRow,currentCol));
                }
            }
        }

        foreach(var visited in pacificVisited)
        {
            if(atlanticVisited.Contains(visited))
                result.Add(new List<int>(){visited.row, visited.col});
        }

        return result;
    }
}

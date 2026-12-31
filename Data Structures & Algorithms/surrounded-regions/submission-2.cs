public class Solution {
    private Queue<(int row, int col)> oQueue = null;
    private bool[,] visitedCells = null;

    private void findOCells(char[][] board) 
    {
        oQueue = new Queue<(int row, int col)>();
        visitedCells = new bool[board.Length, board[0].Length];

        for (int col = 0; col < board[0].Length; col++) {
            if (board[0][col] == 'O') {
                oQueue.Enqueue((0, col));
                visitedCells[0, col] = true;
            }
        }

        for (int row = 1; row < board.Length - 1; row++) {
            if (board[row][0] == 'O') {
                oQueue.Enqueue((row, 0));
                visitedCells[row, 0] = true;
            }
        }

        for (int row = 1; row < board.Length - 1; row++) {
            if (board[row][board[0].Length - 1] == 'O') {
                oQueue.Enqueue((row, board[0].Length - 1));
                visitedCells[row, board[0].Length - 1] = true;
            }
        }

        for (int col = 0; col < board[0].Length; col++) {
            if (board[board.Length - 1][col] == 'O') {
                oQueue.Enqueue((board.Length - 1, col));
                visitedCells[board.Length - 1, col] = true;
            }
        }
    }

    public void Solve(char[][] board)
    {
        findOCells(board);

        int[][] directions = 
        { 
            new int[] { 1, 0 }, 
            new int[] { -1, 0 },
            new int[] { 0, 1 },
            new int[] { 0, -1 } 
        };

        while (oQueue.Count > 0) 
        {
            var (row, col) = oQueue.Dequeue();

            foreach(var direction in directions)
            {
                int currentRow = row + direction[0];
                int currentCol = col + direction[1];

                if(currentRow < 0 || currentCol < 0 || currentRow >= board.Length || currentCol >= board[currentRow].Length)
                continue;

                if(visitedCells[currentRow, currentCol])
                    continue;
                
                if(board[currentRow][currentCol] == 'X')
                    continue;

                oQueue.Enqueue((currentRow, currentCol));
                visitedCells[currentRow, currentCol] = true;
            }
        }

            for(int r = 0; r < board.Length; r++)
            {
                for(int c = 0; c < board[r].Length; c++)
                {
                    if(!visitedCells[r,c] && board[r][c] != 'X')
                        board[r][c] = 'X';
                }
            }
    }
}

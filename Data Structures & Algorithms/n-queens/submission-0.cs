public class Solution 
{
    List<List<string>> result = new List<List<string>>();

    private bool canAttack(char[][] board, int row, int col)
    {
        for(int i = 0; i < board.Length; i++)
            if(board[i][col] == 'Q')
                return true;
            
            int r = row;
            int c = col;

            while(r >= 0 && c < board.Length)
            {
                if(board[r][c] == 'Q')
                    return true;

                r--;
                c++;
            }

            r = row;
            c = col;
            while(r >= 0 && c >= 0)
            {
                if(board[r][c] == 'Q')
                    return true;

                r--;
                c--;
            }

            r = row;
            c = col;
            while(r < board.Length && c < board.Length)
            {
                if(board[r][c] == 'Q')
                    return true;

                r++;
                c++;
            }

            r = row;
            c = col;
            while(r < board.Length && c >= 0)
            {
                if(board[r][c] == 'Q')
                    return true;

                r++;
                c--;
            }

        return false;
    }

    private void SolveNQueens(char[][] board, int row)
    {
        if(row >= board.Length)
        {
            List<string> boardSnapShot = new List<string>();

            for(int i = 0; i < board.Length; i++)
                boardSnapShot.Add(new string(board[i]));

            result.Add(boardSnapShot);

            return;
        }

        for(int i = 0; i < board.Length; i++)
        {
            if(!canAttack(board, row, i))
            {
                board[row][i] = 'Q';
                SolveNQueens(board, row + 1);
                board[row][i] = '.';
            }

        }
    }

    public List<List<string>> SolveNQueens(int n)
    {
        char[][] board = new char[n][];

        for(int row = 0; row < n; row++)
        {
            board[row] = new char[n];
            Array.Fill(board[row], '.');
        }

        SolveNQueens(board, 0);

        return result;
    }
}

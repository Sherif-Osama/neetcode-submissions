public class Solution
{
    private bool Exist(char[][] board, string word, int row, int column, int index)
    {
        if(index == word.Length)
           return true;

        if(row >= board.Length || column >= board[0].Length || row < 0 || column < 0)
            return false;

        if(word[index] != board[row][column])
            return false;
        else
            index++;

        var Current = board[row][column];
        
        board[row][column] = '#';

        if(Exist(board, word, row + 1, column, index))
            return true;

            
        if(Exist(board, word, row - 1, column, index))
            return true;


        if(Exist(board, word, row, column + 1, index))
            return true;


        if(Exist(board, word, row, column - 1, index))
            return true;
        
        board[row][column] = Current;

        return false;
    }

    public bool Exist(char[][] board, string word)
    {
        for(int row = 0; row < board.Length; row++)
        {
            for(int column = 0; column < board[0].Length; column++)
            {
                if(board[row][column] == word[0])
                    if(Exist(board, word, row, column, 0))
                        return true;
            }
        }


        return false;
    }
}
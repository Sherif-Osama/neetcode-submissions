public class TrieNode
{
    public TrieNode[] Children = new TrieNode[26];
    public bool IsEndOfWord = false;
}

public class Solution 
{
    private List<string> result = new List<string>();
    private TrieNode root = new TrieNode();

    private void insert(string word)
    {
        TrieNode currentNode = root;
        int index = 0;

        foreach(var w in word)
        {
            index = w - 'a';

            if(currentNode.Children[index] == null)
                currentNode.Children[index] = new TrieNode();
            
            currentNode = currentNode.Children[index];
        } 

        currentNode.IsEndOfWord = true;
    }

    public void search(char[][] board, int row, int column, TrieNode currentNode, StringBuilder currentWord)
    {
        if(row < 0 || column < 0)
            return;
            
        if(row >= board.Length || column >= board[row].Length)
            return;
        
        if(board[row][column] == '#')
             return;

        if(currentNode.Children[board[row][column] - 'a'] == null)
            return;
        
        currentNode = currentNode.Children[board[row][column] - 'a'];

        currentWord.Append(board[row][column]);

        if(currentNode.IsEndOfWord)
        {
            result.Add(currentWord.ToString());
            currentNode.IsEndOfWord = false;
        }
        char Temp = board[row][column];

        board[row][column] = '#';

        search(board, row + 1, column, currentNode, currentWord);
        search(board, row - 1, column, currentNode, currentWord);
        search(board, row, column + 1, currentNode, currentWord);
        search(board, row, column - 1, currentNode, currentWord);

        currentWord.Remove(currentWord.Length - 1, 1);
        board[row][column] = Temp;
    }

    public List<string> FindWords(char[][] board, string[] words)
    {

        foreach(var word in words)
            insert(word);

        for(int row = 0; row < board.Length; row++)
        {
            for(int column = 0; column < board[row].Length; column++)
            {
                if(root.Children[board[row][column] - 'a'] != null)
                    search(board, row, column, root, new StringBuilder());
            }
        }
        return result;
    }
}
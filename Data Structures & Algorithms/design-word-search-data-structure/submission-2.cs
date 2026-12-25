private class TrieNode 
{
    public TrieNode[] Children = new TrieNode[26];
    public bool IsEndOfWord = false;
}

public class WordDictionary 
{
    private TrieNode root = new TrieNode();
    int index = 0;

    public WordDictionary() => root = new TrieNode();   
    
    public void AddWord(string word) 
    {
        TrieNode currentNode = root;

        foreach(var w in word)
        {
            index = w - 'a';
            if(currentNode.Children[index] == null)
                currentNode.Children[index] = new TrieNode();
            
            currentNode = currentNode.Children[index];
        }

        currentNode.IsEndOfWord = true;
    }
    
    public bool Search(string word)
    {
       return Search(word, 0, root);
    }

    private bool Search(string word, int index, TrieNode currentNode)
    {
        if(index >= word.Length)
            return currentNode.IsEndOfWord;

        if(word[index] == '.')
        {
            for(int i = 0; i < 26; i++)
            {
                if(currentNode.Children[i] != null)
                    if(Search(word, index + 1, currentNode.Children[i]))
                        return true;
            }

            return false;
        }

            int Child = word[index] - 'a';
            if(currentNode.Children[Child] != null)
                return Search(word, index + 1, currentNode.Children[Child]);
            else
                return false;
    }
}
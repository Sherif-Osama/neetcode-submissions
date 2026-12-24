internal class TrieNode
{
    public TrieNode[] Children = new TrieNode[26];
    public bool IsEndOfWord = false;
}

public class PrefixTree 
{
    private TrieNode root = null;
    private int index = 0;

    public PrefixTree()
    {
        root = new TrieNode();
    }
    
    public void Insert(string word) 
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
        TrieNode currentNode = root;

        foreach (var  w in word)
        {
            index = w - 'a';

            if(currentNode.Children[index] == null)
                return false;

            currentNode = currentNode.Children[index];
        }

        return currentNode.IsEndOfWord;
    }
    
    public bool StartsWith(string prefix)
    {
        TrieNode currentNode = root;
        foreach (var w in prefix)
        {
            index = w - 'a';

            if(currentNode.Children[index] == null)
                return false;

            currentNode = currentNode.Children[index];
        }

        return true;
    }
}
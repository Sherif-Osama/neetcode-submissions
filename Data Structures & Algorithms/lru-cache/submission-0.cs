
public class LRUCache 
{
    int _capacity = 0;
    Dictionary<int ,LinkedListNode<(int key, int val)>> Pairs;
    LinkedList<(int key, int val)> LRU;

    public LRUCache(int capacity)
    {
        _capacity = capacity;
        Pairs = new Dictionary<int,LinkedListNode<(int key, int val)>>();
        LRU = new LinkedList<(int key, int val)>();
    }
    
    public int Get(int key) 
    {
        if(!Pairs.ContainsKey(key))
            return -1;

        LRU.Remove(Pairs[key]);
        LRU.AddFirst(Pairs[key]);

        return Pairs[key].Value.val;
    }
    
    public void Put(int key, int value)
    {  
        if(_capacity <= Pairs.Count() && !Pairs.ContainsKey(key))
        {
            Pairs.Remove(LRU.Last.Value.key);
            LRU.RemoveLast();
        }

        if(Pairs.ContainsKey(key))
            LRU.Remove(Pairs[key]);

        var NewNode = new LinkedListNode<(int key, int val)>((key,value));
        LRU.AddFirst(NewNode);
        Pairs[key] = NewNode;
    }
}

//Note: I hate this question.
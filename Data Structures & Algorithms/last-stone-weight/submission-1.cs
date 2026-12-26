public class Solution
{
    public int LastStoneWeight(int[] stones)
    {
      PriorityQueue<int,int> MaxHeap = new PriorityQueue<int,int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));

        foreach(var s in stones)
            MaxHeap.Enqueue(s,s);

        while(MaxHeap.Count > 1)
        {
            int first = MaxHeap.Dequeue();
            int second = MaxHeap.Dequeue();

            if(first > second)
                MaxHeap.Enqueue((first - second), (first - second));
        }

        return MaxHeap.Count > 0 ? MaxHeap.Dequeue() : 0;
    }
}
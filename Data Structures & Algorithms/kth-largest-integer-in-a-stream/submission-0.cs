public class KthLargest 
{
    private PriorityQueue<int, int> minHeap;
    private int numbers;
    
    public KthLargest(int k, int[] nums)
    {
        numbers = k;
        minHeap = new PriorityQueue<int, int>();

        foreach (int num in nums)
        {
            minHeap.Enqueue(num, num);

            if (minHeap.Count > k)
                minHeap.Dequeue();
        }
    }
    
    public int Add(int val)
    {
        minHeap.Enqueue(val, val);

        if (minHeap.Count > numbers)
            minHeap.Dequeue();

        return minHeap.Peek();
    }
}

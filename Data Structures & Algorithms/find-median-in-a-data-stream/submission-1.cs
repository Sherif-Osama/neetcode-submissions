public class MedianFinder
{
    private PriorityQueue<int,int> firstHalf = null;
    private PriorityQueue<int,int> secondHalf = null;

    public MedianFinder()
    {
        firstHalf = new PriorityQueue<int,int>(Comparer<int>.Create((a, b ) => b.CompareTo(a)));
        secondHalf = new PriorityQueue<int,int>();
    }
    
    public void AddNum(int num)
    {
        if(firstHalf.Count == 0 || firstHalf.Peek() > num)
            firstHalf.Enqueue(num, num);
        else
            secondHalf.Enqueue(num, num);

        if(Math.Abs(firstHalf.Count - secondHalf.Count) > 1)
        {
            if(secondHalf.Count < firstHalf.Count)
                secondHalf.Enqueue(firstHalf.Peek(),firstHalf.Dequeue());
            else
                firstHalf.Enqueue(secondHalf.Peek() ,secondHalf.Dequeue());
        }
    }
    
    public double FindMedian()
    {
        if(secondHalf.Count == 0)
            return (double)firstHalf.Peek();

        if(secondHalf.Count == firstHalf.Count)
            return (double)(secondHalf.Peek() + firstHalf.Peek()) / 2;

        return secondHalf.Count > firstHalf.Count ? (double)secondHalf.Peek() : (double)firstHalf.Peek();
    }
}

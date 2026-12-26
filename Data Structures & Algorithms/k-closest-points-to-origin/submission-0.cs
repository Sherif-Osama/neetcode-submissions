public class Solution 
{
    public int[][] KClosest(int[][] points, int k)
    {
        PriorityQueue<int,double> minHeap = new PriorityQueue<int,double>(Comparer<double>.Create((a,b) => b.CompareTo(a)));
        var result = new List<int[]>();
        for(int i = 0; i < points.Length; i++)
        {
            minHeap.Enqueue(i, Math.Sqrt((Math.Pow((points[i][0] - 0), 2) + Math.Pow((points[i][1] - 0),2))));

            if(minHeap.Count > k)
                minHeap.Dequeue();
        }

        while(minHeap.Count > 0)
        {
            result.Add(points[minHeap.Dequeue()]);
        }

        return result.ToArray();
    }
}

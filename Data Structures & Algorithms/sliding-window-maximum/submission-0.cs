
public class Solution
{
    public int[] MaxSlidingWindow(int[] nums, int k)
    {
        var Nodes = new LinkedList<int>();
        var Result = new List<int>();

        for (int i = 0; i < nums.Length; i++)
        {
            if (Nodes.Count > 0 && Nodes.First.Value <= i - k)
                Nodes.RemoveFirst();

            while (Nodes.Count > 0 && nums[Nodes.Last.Value] <= nums[i])
                Nodes.RemoveLast();

            Nodes.AddLast(i);

            if (i >= k - 1)
                Result.Add(nums[Nodes.First.Value]);
        }

        return Result.ToArray();
    }
}

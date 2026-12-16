public class Solution
{
    private List<List<int>> result = new List<List<int>>();

    private void SubsetsWithDup(int[] nums, List<int> current, int index)
    {
        if(index >= nums.Length)
        {
            result.Add(new List<int>(current));
            return;
        }

        current.Add(nums[index]);

        SubsetsWithDup(nums, current, index + 1);

        while(index + 1 < nums.Length && nums[index] == nums[index + 1])
        {
            index++;
        }

        current.RemoveAt(current.Count - 1);

        SubsetsWithDup(nums, current, index + 1);
    }

    public List<List<int>> SubsetsWithDup(int[] nums)
    {
        Array.Sort(nums);

        SubsetsWithDup(nums, new List<int>(), 0);
        return result;        
    }
}

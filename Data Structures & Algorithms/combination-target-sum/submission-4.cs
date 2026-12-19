public class Solution
{
    private void CombinationSum(int[] nums, int target, int index, List<List<int>> result, List<int> current,int sum)
    {
        if (index >= nums.Length || sum > target)
            return;

        if (sum == target)
        {
            result.Add(new List<int>(current));
            return;
        }

        current.Add(nums[index]);

        CombinationSum(nums, target, index, result, current, sum + nums[index]);

        current.RemoveAt(current.Count - 1);

        CombinationSum(nums, target, index + 1, result, current, sum);
    }

    public List<List<int>> CombinationSum(int[] nums, int target)
    {
        var result = new List<List<int>>();
        CombinationSum(nums, target, 0, result, new List<int>(), 0);
        return result;
    }
}
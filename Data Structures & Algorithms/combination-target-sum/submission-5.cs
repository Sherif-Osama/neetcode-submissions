public class Solution
{
    private List<List<int>> result = new List<List<int>>();
    int Sum = 0;
    private void CombinationSum(int[] nums, int target, List<int> currentList, int index)
    {
        if(Sum == target)
        {
            result.Add(new List<int>(currentList));
            return;
        }

        if(index >= nums.Length)
            return;
        
        if(Sum > target)
            return;

        currentList.Add(nums[index]);

        Sum += nums[index];
        CombinationSum(nums, target, currentList, index);

        Sum -= nums[index];
        currentList.RemoveAt(currentList.Count - 1);
        CombinationSum(nums, target, currentList, index + 1);
    }

    public List<List<int>> CombinationSum(int[] nums, int target)
    {
        CombinationSum(nums, target, new List<int>(), 0);
        return result;
    }
}
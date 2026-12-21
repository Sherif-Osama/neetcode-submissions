public class Solution
{
    private List<List<int>> result = new List<List<int>>();

    private void Subsets(int[] nums, List<int> currentList, int index)
    {
        if(index >= nums.Length)
        {
            result.Add(new List<int>(currentList));
            return;
        }

        currentList.Add(nums[index]);
        Subsets(nums, currentList, index + 1);

        currentList.Remove(nums[index]);
        Subsets(nums, currentList, index + 1);
    }

    public List<List<int>> Subsets(int[] nums) 
    {
        Subsets(nums, new List<int>(), 0);
        return result;
    }
}

public class Solution 
{
    private List<List<int>> result = new List<List<int>>();

    private void SubsetsWithDup(int[] nums, int index, List<int> currentList)
    {
        if(index >= nums.Length)
        {
            result.Add(new List<int>(currentList));
            return;
        }

        currentList.Add(nums[index]);
        SubsetsWithDup(nums, index + 1, currentList);

        while(index + 1 < nums.Length && nums[index] == nums[index + 1])
            index++;

        currentList.RemoveAt(currentList.Count - 1);
        SubsetsWithDup(nums, index + 1, currentList);
    }

    public List<List<int>> SubsetsWithDup(int[] nums)
    {
        Array.Sort(nums);

        SubsetsWithDup(nums, 0, new List<int>());

        return result;
    }
}

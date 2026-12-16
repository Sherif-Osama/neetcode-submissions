public class Solution 
{
    private List<List<int>> result = new List<List<int>>();

    private void Permute(int[] nums, int index)
    {
        if(index >= nums.Length)
        {
            result.Add(new List<int>(nums.ToList()));
            return;
        }
        
        for(int i = index; i < nums.Length; i++)
        {
            (nums[index], nums[i]) = (nums[i], nums[index]);
            Permute(nums, index + 1);
            (nums[index], nums[i]) = (nums[i], nums[index]);
        }
    }

    public List<List<int>> Permute(int[] nums)
    {
        Permute(nums, 0);
        return result;
    }
}
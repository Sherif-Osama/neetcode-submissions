public class Solution
{
    private void Subsets(int[] nums, List<List<int>> results, List<int> current, int currentIndex)
    {
        if(currentIndex >= nums.Length)
        {
            results.Add(new List<int>(current));
            return;
        }

        current.Add(nums[currentIndex]);


        Subsets(nums, results, current, currentIndex + 1);

        current.Remove(nums[currentIndex]);

        Subsets(nums, results, current, currentIndex + 1);

    }

    public List<List<int>> Subsets(int[] nums) 
    {
        List<List<int>> result = new List<List<int>>();
        var current = new List<int>();

        Subsets(nums, result, current, 0);

        return result;
    }
}

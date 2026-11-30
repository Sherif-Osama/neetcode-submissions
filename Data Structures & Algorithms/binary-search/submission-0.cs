public class Solution 
{
    public int Search(int[] nums, int target) 
    {
        int Left = 0;
        int Right = nums.Length -1;
        int mid = 0;

        while(Left <= Right)
        {
            mid = Left + (Right - Left) / 2;

            if(target > nums[mid])
            {
                Left = mid + 1;
            }
            else if(target < nums[mid])
            {
                Right = mid - 1; 
            }
            else if(target == nums[mid])
            {
                return mid;
            }
        }

        return -1;  
    }
}

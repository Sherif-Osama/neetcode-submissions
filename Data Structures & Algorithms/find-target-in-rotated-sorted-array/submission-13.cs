public class Solution 
{
    public int Search(int[] nums, int target) 
    {
        int Left = 0;
        int Right = nums.Length - 1;
        int mid = 0;

        while(Left <= Right)
        {
            mid = Left + (Right - Left) / 2;

            if(nums[mid] == target)
                return mid;
            if(nums[mid] >= nums[Left])
            {
                if(target >= nums[Left] && target < nums[mid])
                    Right = mid - 1;
                else
                    Left = mid + 1;
            }
            else if(nums[mid] <= nums[Right])
            {
                if(target <= nums[Right] && target > nums[mid])
                 Left = mid + 1;
                else
                 Right = mid - 1;
            }
        }

        return -1;
    }
}
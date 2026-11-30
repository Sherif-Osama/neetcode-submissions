public class Solution
{
    public int FindMin(int[] nums)
    {
        if(nums.Length == 1)
            return nums[0];
        
        if(nums.Length == 2)
            return Math.Min(nums[0], nums[1]);
            
        int Left = 0;
        int Right = nums.Length - 1;
        int Mid = 0;
        int Min = 1000;

        if(nums[Left] < nums[Right])
            return nums[Left];

        while(Left < Right)
        {
            Mid = Left + (Right - Left) / 2;

            Min = Math.Min(Min, nums[Mid]);
            
            if(nums[Left] < nums[Mid])
            {
                Left =  Mid + 1;

            }
            else
            {
                Right = Mid;
            }

            if(Right > 0)
                Min = Math.Min(Min, nums[Right]);

            if(Left < nums.Length)
                Min = Math.Min(Min, nums[Left]);
        }

        return Min;
    }
}
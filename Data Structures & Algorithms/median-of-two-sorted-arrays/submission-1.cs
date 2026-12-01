public class Solution
{
    public double FindMedianSortedArrays(int[] nums1, int[] nums2)
    {
        if(nums1.Length > nums2.Length)
            (nums1, nums2) = (nums2, nums1);

        int Total = nums1.Length + nums2.Length;
        int Half = (Total + 1 ) / 2;
        int Left = 0;
        int Right = nums1.Length;
        int Midnums1 = 0;
        int Midnums2 = 0;
        int LeftMax1 = 0;
        int RightMin1 = 0;
        int LeftMax2 = 0;
        int RightMin2 = 0;
        double Median = 0;

        while(true)
        {
            Midnums1 = Left + (Right - Left) / 2;
            Midnums2 = Half - Midnums1;

            LeftMax1 = Midnums1 > 0 ? nums1[Midnums1 - 1] : int.MinValue;
            RightMin1 = Midnums1 < nums1.Length ? nums1[Midnums1] : int.MaxValue;

            LeftMax2 = Midnums2 > 0 ? nums2[Midnums2 - 1] : int.MinValue;
            RightMin2 = Midnums2 < nums2.Length ? nums2[Midnums2] : int.MaxValue;

            if(LeftMax1 <= RightMin2 && LeftMax2 <= RightMin1)
            {
                if(Total % 2 != 0)
                    return Math.Max(LeftMax1,LeftMax2);
                else 
                    return (Math.Max(LeftMax1, LeftMax2) + Math.Min(RightMin1, RightMin2)) / 2.0;
            }
            else if(LeftMax1 > RightMin2)
                Right = Midnums1 - 1;
            else 
                Left = Midnums1 + 1;
        }
        
        return Median;

        //Note : I hate this question, for real
    }
}
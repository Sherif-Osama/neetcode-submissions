public class Solution
{
    bool CanComplete(int rate, int h, int[] piles)
    {
        int TotalHours = 0;

        for(int i = 0; i < piles.Length; i++)
        {
            TotalHours += (int)Math.Ceiling((double)piles[i] / rate);

            if(TotalHours > h)
                return false;
        }

        return TotalHours <= h;
    }

    public int MinEatingSpeed(int[] piles, int h)
    {
        int k = 0;
        int Right = piles.Max();
        int Left = 1;
        int mid = 0;

        while(Left <= Right)
        {
            mid = Left + (Right - Left) / 2;

            if(CanComplete(mid, h, piles))
            {
                Right = mid - 1;
                k = mid;
            }
            else
                Left = mid + 1;
        }

        return k;
    }
}
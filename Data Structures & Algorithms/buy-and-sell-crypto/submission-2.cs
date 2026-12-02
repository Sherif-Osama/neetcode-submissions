public class Solution 
{
    public int MaxProfit(int[] prices)
    {
        int Left = 0;
        int MaxPro = 0;

        for(int i = 1; i < prices.Length; i++)
        {
            if(prices[Left] <= prices[i])
                MaxPro = Math.Max(MaxPro, (prices[i] - prices[Left]));
            else
                Left = i ;
        }   

        return MaxPro;
    }
}
public class Solution 
{
    public int LengthOfLongestSubstring(string s) 
    {
        if(s.Length == 0)
            return 0;
        else if(s.Length == 1)
            return 1;

        int LongestLength = 0;
        int CurrentLength = 0;
        int Left = 0;
        int[] Frequency = new int[128];
        Frequency[s[Left]]++;

        for(int i = 1; i < s.Length; i++)
        {
            Frequency[s[i]]++;
            while(Frequency[s[i]] > 1)
            {
                Frequency[s[Left]]--;
                Left++;
            }
            CurrentLength = i - Left + 1;
            LongestLength = Math.Max(LongestLength, CurrentLength);
        }

        return LongestLength;
    }
}
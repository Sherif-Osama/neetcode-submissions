public class Solution 
{
    public bool CheckInclusion(string s1, string s2)
    {
        if(s1.Length > s2.Length)
            return false;

        int Left = 0;
        int[] Frequency = new int[26];
        int[] WindowFrequency = new int[26];

        foreach(var c in s1)
            Frequency[c - 'a']++;

        for(int i = 0; i < s2.Length; i++)
        {
            WindowFrequency[s2[i] - 'a']++;

            if((i - Left + 1) == s1.Length)
            {
             if(Frequency.SequenceEqual(WindowFrequency))
                    return true;

                WindowFrequency[s2[Left] - 'a']--;
                Left++; 
            }
        }

        return false;
    }
}

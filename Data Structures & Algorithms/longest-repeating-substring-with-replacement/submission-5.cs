public class Solution
{
    public int CharacterReplacement(string s, int k)
    {
        if(k == 0 && s.Length == 1)
            return 1;
        int Left = 0;
        int MaxLength = 0;
        int MaxFrequency = 0;
        int[] Frequency = new int[26];

        Frequency[s[Left] - 'A']++;
        MaxFrequency = Frequency[s[Left] - 'A'];

        for(int i = 1; i < s.Length; i++)
        {
            Frequency[s[i] - 'A']++;
            MaxFrequency = Math.Max(MaxFrequency, Frequency[s[i] - 'A']);

            while((i - Left + 1) - MaxFrequency > k)
            {
                Frequency[s[Left] - 'A']--;
                Left++;
            }
            
            MaxLength = Math.Max(MaxLength, (i - Left + 1));
        }

        return MaxLength;
    }
}
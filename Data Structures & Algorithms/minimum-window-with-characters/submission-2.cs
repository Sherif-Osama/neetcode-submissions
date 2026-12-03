public class Solution
{
    public string MinWindow(string s, string t) 
    {
        if(t.Length > s.Length)
            return "";

        int Left = 0;
        int Start = 0;
        int Count = 0;
        int CurrentLength = 0;
        int Length = s.Length + 1;
        int[] WindowFrequency = new int[128];
        int[] Frequency = new int[128];

        foreach(var c in t)
            Frequency[c]++;
        
        for(int i = 0; i < s.Length; i++)
        {
            if(WindowFrequency[s[i]] < Frequency[s[i]])
                Count++;

                WindowFrequency[s[i]]++;

                while(Count == t.Length)
                {
                    CurrentLength = (i - Left) + 1;
                    if(CurrentLength < Length)
                    {
                        Start = Left;
                        Length = CurrentLength;
                    }

                    WindowFrequency[s[Left]]--;

                    if(WindowFrequency[s[Left]] < Frequency[s[Left]] && Frequency[s[Left]] > 0)
                      Count--;

                    Left++;
                }
        }

        return (Length >= s.Length + 1) ? "": s.Substring(Start, Length);
    }
}

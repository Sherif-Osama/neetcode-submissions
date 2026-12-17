public class Solution
{
    private List<List<string>> result = new List<List<string>>();

    private bool IsPalindrome(string s)
    {
        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            if (s[left] != s[right])
                return false;

            left++;
            right--;
        }

        return true;
    }

    private void Partition(string s, int index, List<string> currentList)
    {
        if(index >= s.Length)
        {
            result.Add(new List<string>(currentList));
            return;
        }

        for(int i = index; i < s.Length; i++)
        {
            string subS = s.Substring(index, i - index + 1);


            if(IsPalindrome(subS))
            {
                currentList.Add(subS);
                Partition(s, i + 1, currentList);
                currentList.RemoveAt(currentList.Count - 1);
            }
        }
    }

    public List<List<string>> Partition(string s)
    {

        Partition(s, 0, new List<string>());
        return result;
    }
}

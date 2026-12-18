public class Solution
{
    private List<string> result = new List<string>();
    private string[] letters = { "", "", "abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz" };

    private void LetterCombinations(string digits, int index, StringBuilder currentString)
    {
        if(index >= digits.Length)
        {
            result.Add(currentString.ToString());
            return;
        }

        int number = int.Parse(digits[index].ToString());

        for(int i = 0; i < letters[number].Length ; i++)
        {
            currentString.Append(letters[number][i]);

            LetterCombinations(digits, index + 1, currentString);

            currentString.Remove(currentString.Length - 1, 1);
        }
    }

    public List<string> LetterCombinations(string digits)
    {
        if(digits.Length < 1)
            return result;

        LetterCombinations(digits, 0, new StringBuilder());

        return result;
    }
}

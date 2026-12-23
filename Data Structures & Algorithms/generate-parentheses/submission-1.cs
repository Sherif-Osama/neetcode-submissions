public class Solution 
{
    private List<string> result = new List<string>();
    private void GenerateParenthesis(int n, int open, int close, StringBuilder parentheses)
    {
        if(parentheses.Length >= n * 2)
        {
            if(open == close)
                result.Add(parentheses.ToString());
            return;
        }

            if(open < n)
            {
                GenerateParenthesis(n, open + 1, close, parentheses.Append("("));
                parentheses.Remove(parentheses.Length - 1, 1);
            }

            if(close < open)
            {
                GenerateParenthesis(n, open, close + 1, parentheses.Append(")"));
                parentheses.Remove(parentheses.Length - 1, 1);
            }
    }

    public List<string> GenerateParenthesis(int n)
    {
        GenerateParenthesis(n, 0,0, new StringBuilder());

        return result;
    }
}
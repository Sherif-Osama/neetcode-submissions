public class Solution 
{  
    private List<string> result = new List<string>();

    private void GenerateParenthesis(int n, StringBuilder parentheses, int close, int open)
    {
        if(parentheses.Length >= n * 2)
        {
            if(close == open)
                result.Add(parentheses.ToString());

            return;
        }

        if(open < n)
        {
         parentheses.Append("(");
         GenerateParenthesis(n, parentheses,close,  open + 1);
         parentheses.Remove(parentheses.Length - 1, 1);
        }

        
        if(close < open)
        {
         parentheses.Append(")");
         GenerateParenthesis(n, parentheses, close + 1, open);
         parentheses.Remove(parentheses.Length - 1, 1);
        }
    }

    public List<string> GenerateParenthesis(int n)
    {
        GenerateParenthesis(n, new StringBuilder(),0,0);

        return result;
    }
}
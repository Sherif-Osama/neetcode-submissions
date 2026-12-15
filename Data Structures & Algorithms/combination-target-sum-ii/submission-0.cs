public class Solution
{
    List<List<int>> result = null; 
    private void CombinationSum2(int[] candidates, int target, List<int> current,int index, int sum)
    {
                if(sum == target)
        {
            result.Add(new List<int>(current));
            return;
        }
        if(index >= candidates.Length)
            return;
        
        if(sum > target)
            return;
        



        current.Add(candidates[index]);

        CombinationSum2(candidates, target, current, index + 1, sum + candidates[index]);

        current.RemoveAt(current.Count - 1);

        while (index + 1 < candidates.Length && candidates[index] == candidates[index + 1])
        {
            index++;
        }

        CombinationSum2(candidates, target, current, index + 1, sum);
    }

    public List<List<int>> CombinationSum2(int[] candidates, int target)
    {
        Array.Sort(candidates);

        result =  new List<List<int>>();

        CombinationSum2(candidates, target, new List<int>(), 0, 0);

        return result;
    }
}

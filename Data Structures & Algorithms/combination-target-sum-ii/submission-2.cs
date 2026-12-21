public class Solution
{
    private List<List<int>> result = new List<List<int>>();
    int Sum = 0;

    private void CombinationSum2(int[] candidates, int target, List<int> currentList, int index)
    {
        if(Sum == target)
        {
            result.Add(new List<int>(currentList));
            return;
        }

        if(index >= candidates.Length)
            return;

        if(Sum > target)
            return;

        currentList.Add(candidates[index]);
        Sum += candidates[index];
        CombinationSum2(candidates, target, currentList, index + 1);

        currentList.RemoveAt(currentList.Count - 1);
        Sum -= candidates[index];

        while(index + 1 < candidates.Length && candidates[index] == candidates[index + 1])
            index++;
            
        CombinationSum2(candidates, target, currentList, index + 1);
    }

    public List<List<int>> CombinationSum2(int[] candidates, int target)
    {
        Array.Sort(candidates);

        CombinationSum2(candidates, target, new List<int>(), 0);
        return result;
    }
}
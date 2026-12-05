/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution 
{
    private (bool IsBalanced, int Length) IsBalancedTree(TreeNode node)
    {
        if(node == null)
            return (true, 0);

        var Left  = IsBalancedTree(node.left);
        var Right = IsBalancedTree(node.right);

        if(Left.IsBalanced && Right.IsBalanced)
        {
            return (Math.Abs(Left.Length - Right.Length) <= 1,1 + Math.Max(Left.Length, Right.Length));
        }

        return (false, 1 + Math.Max(Left.Length, Right.Length));
    }

    public bool IsBalanced(TreeNode root)
    {    
        if(root == null)
            return true;

        return IsBalancedTree(root).IsBalanced;
    }
}

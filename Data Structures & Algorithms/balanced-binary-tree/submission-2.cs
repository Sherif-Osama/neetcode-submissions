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
    bool Balanced = true;
    
    private int IsBalancedTree(TreeNode node)
    {
        if(node == null)
            return 0;

  
           int left = IsBalancedTree(node.left);
           int right = IsBalancedTree(node.right);

           if(Balanced)
           Balanced = (Math.Abs(left - right) <= 1);

        return 1 + Math.Max(left, right);
    }

    public bool IsBalanced(TreeNode root) 
    {
        IsBalancedTree(root);

        return Balanced;
    }
}
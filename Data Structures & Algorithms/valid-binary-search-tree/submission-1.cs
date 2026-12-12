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
    private bool IsValidBST(TreeNode node,int MaxVal, int MinVal)
    {
        if(node == null)
            return true;

        if(node.val >= MaxVal || node.val <= MinVal)
            return false;

          var left = IsValidBST(node.left, node.val, MinVal);
          var right = IsValidBST(node.right, MaxVal, node.val);
        

        return left && right;
    }

    public bool IsValidBST(TreeNode root)
    {    
        return IsValidBST(root, int.MaxValue, int.MinValue);
    }
}
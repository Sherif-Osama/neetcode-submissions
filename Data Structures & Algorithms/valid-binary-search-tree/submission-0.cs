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
    public bool IsValidBSTree(TreeNode node, int MaxVal, int MimVal)
    {
        if(node == null)
            return true;
        
        if(MaxVal <= node.val || node.val <= MimVal)
         return false;

        bool IsValidLeft = IsValidBSTree(node.left, node.val , MimVal);
        bool IsValidRight = IsValidBSTree(node.right, MaxVal, node.val);

        return IsValidLeft && IsValidRight;
    }

    public bool IsValidBST(TreeNode root)
    {
        return IsValidBSTree(root, int.MaxValue, int.MinValue);
    }
}
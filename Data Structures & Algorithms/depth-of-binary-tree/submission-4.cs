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
    public int Depth(TreeNode node, int CurrentDepth)
    {
        if(node == null)
         return CurrentDepth;
 
       int LeftDepth = Depth(node.left, CurrentDepth + 1);
       int RightDepth = Depth(node.right, CurrentDepth + 1);

        return Math.Max(LeftDepth, RightDepth);
    }

    public int MaxDepth(TreeNode root) 
    {
        if(root == null)
            return 0;

        return Depth(root, 0);
    }
}

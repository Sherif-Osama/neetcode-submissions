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
    private int MaxDepth(TreeNode node, int Depth)
    {
        if(node == null)
            return Depth;
        
        int left = MaxDepth(node.left, Depth + 1);
        int right = MaxDepth(node.right, Depth + 1);

        return Math.Max(left, right);
    }

    public int MaxDepth(TreeNode root)
    {
        if(root == null)
            return 0;
        else if(root.left == null && root.right == null)
            return 1;

        return MaxDepth(root,0);
    }
}
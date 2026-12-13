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
    int MaxSum = int.MinValue;

    private int MaximumPathInTree(TreeNode node)
    {
        if(node == null)
            return 0;
        
        int LeftSum = MaximumPathInTree(node.left);

        int RightSum = MaximumPathInTree(node.right);

        if(RightSum < 0)
            RightSum = 0;
        if(LeftSum < 0)
          LeftSum = 0;

        MaxSum = Math.Max(MaxSum, LeftSum + RightSum + node.val);

        return Math.Max(LeftSum + node.val, RightSum + node.val);
    }

    public int MaxPathSum(TreeNode root)
    {
        MaximumPathInTree(root);

        return MaxSum;
    }
}
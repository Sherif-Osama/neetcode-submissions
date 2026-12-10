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
    int MaxDiameter = 0;

    private int Diameter(TreeNode node)
    {
        if(node == null)
            return 0;

        int left = Diameter(node.left);
        int right = Diameter(node.right);

        MaxDiameter = Math.Max(MaxDiameter, left + right);

        return 1 + Math.Max(left, right);
    }

    public int DiameterOfBinaryTree(TreeNode root) 
    {
        Diameter(root);

        return MaxDiameter;
    }
}

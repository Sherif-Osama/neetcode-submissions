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
    private (int Depth,int Diameter) DiameterOfTree(TreeNode node)
    {
        if(node == null)
            return (0, 0);

        (int Depth, int Diameter) Left = DiameterOfTree(node.left);
        (int Depth, int Diameter) Right = DiameterOfTree(node.right);


        int Depth = 1 + Math.Max(Left.Depth, Right.Depth);
        int Diameter = Math.Max(Left.Depth + Right.Depth, Math.Max(Left.Diameter, Right.Diameter));

        return (Depth, Diameter);
    }

    public int DiameterOfBinaryTree(TreeNode root)
    {
        if(root == null)
            return 0;
        
        return DiameterOfTree(root).Diameter;
    }
}

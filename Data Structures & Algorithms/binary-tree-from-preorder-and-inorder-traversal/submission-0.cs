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
    private int PreorderIndex = 0;
    private int InorderIndex = 0;

    private TreeNode Build(int[] preorder, int[] inorder, int? stopValue)
    {
        if (InorderIndex < inorder.Length && stopValue == inorder[InorderIndex])
            return null;

        if (PreorderIndex >= preorder.Length)
            return null;
            
        TreeNode node = new TreeNode(preorder[PreorderIndex]);
        PreorderIndex++;

        node.left = Build(preorder, inorder, node.val);


        InorderIndex++;

        
        node.right = Build(preorder, inorder, stopValue);

        return node;
    }

    public TreeNode BuildTree(int[] preorder, int[] inorder)
    {
        PreorderIndex = 0;
        InorderIndex = 0;

        return Build(preorder, inorder, null);
    }
}
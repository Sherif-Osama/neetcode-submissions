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
    private int index = 0;

    public int KSmallest(TreeNode node)
    {
        if(node == null)
         return 0;

        int left  = KSmallest(node.left);

        if(left > 0)
            return left;

        index--;

        if(index == 0)
            return node.val;

        int right = KSmallest(node.right);

        if(right > 0)
            return right;

        return 0;
    }

    public int KthSmallest(TreeNode root, int k) 
    {
        index = k;
        return KSmallest(root);
    }
}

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
    public int KSmallest(TreeNode node, ref int index)
    {
        if(node == null)
         return 0;

        int left  = KSmallest(node.left , ref index);

        if(left > 0)
            return left;

        index--;

        if(index == 0)
            return node.val;

        int right = KSmallest(node.right, ref index);

        if(right > 0)
            return right;

        return 0;
    }

    public int KthSmallest(TreeNode root, int k) 
    {
        return KSmallest(root, ref k);
    }
}

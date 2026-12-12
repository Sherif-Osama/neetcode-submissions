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
    int Index = 0;

    private int GetKthSmallest(TreeNode node)
    {
        if(node == null)
            return 0;
        

        
        int left = GetKthSmallest(node.left);

        if(left != 0)
            return left;

        Index--;

        if(Index == 0)
            return node.val;
            
        int right = GetKthSmallest(node.right);

        if(right != 0)
            return right;

        return 0;
    }

    public int KthSmallest(TreeNode root, int k)
    {
        Index = k;

        return GetKthSmallest(root);     
    }
}

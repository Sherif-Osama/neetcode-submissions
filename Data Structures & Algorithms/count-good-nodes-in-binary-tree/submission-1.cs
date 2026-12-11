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
    private int Count = 0;
    
    private void CountGoodNodes(TreeNode node, int MaxValue)
    {
        if(node == null)
            return;

        if(MaxValue <= node.val)
        {
            MaxValue = node.val;
            Count++;
        }

        CountGoodNodes(node.left, MaxValue);
        CountGoodNodes(node.right, MaxValue);
    }

    public int GoodNodes(TreeNode root)
    {
        CountGoodNodes(root, root.val);
        return Count;
    }
}
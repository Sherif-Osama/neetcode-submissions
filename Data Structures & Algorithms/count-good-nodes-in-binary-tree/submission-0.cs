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
    public int GetGoodNodes(TreeNode node, int MaxVal)
    {
        if(node == null)
         return 0; 

        int Count = 0;

        if(node.val >= MaxVal)
            Count = 1;
 

       MaxVal = Math.Max(MaxVal, node.val);
       int left =  GetGoodNodes(node.left, MaxVal);
       int right = GetGoodNodes(node.right, MaxVal);
       
        return right + left + Count;
    }

    public int GoodNodes(TreeNode root)
    {
        return GetGoodNodes(root, root.val);
    }
}

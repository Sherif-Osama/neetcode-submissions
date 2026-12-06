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
    public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q)
    {
        TreeNode CurrentNode = root;

        while(CurrentNode != null)
        {
            if(CurrentNode.val > p.val && CurrentNode.val < q.val)
                return CurrentNode;
            if(CurrentNode.val < p.val && CurrentNode.val > q.val)
                return CurrentNode;

        if(CurrentNode.val > p.val && CurrentNode.val > q.val)
                CurrentNode = CurrentNode.left;
        else if(CurrentNode.val < p.val && CurrentNode.val < q.val)
            CurrentNode = CurrentNode.right;

            if(CurrentNode.val == p.val || CurrentNode.val == q.val)
                return CurrentNode;

        }

        return null;
    }
}


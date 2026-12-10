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
    public bool IsSameTree(TreeNode p, TreeNode q)
    {
        if(p == null && q != null)
            return false;
         if(p != null && q == null)
            return false;
        var Tree1 = new Stack<TreeNode>();
        var Tree2 = new Stack<TreeNode>();
        TreeNode CurrentNode1 = null;
        TreeNode CurrentNode2 = null;
        Tree1.Push(p);
        Tree2.Push(q);

        while(Tree1.Count > 0)
        {
            CurrentNode1 = Tree1.Pop();
            CurrentNode2 = Tree2.Pop();

            if(CurrentNode1 == null && CurrentNode2 == null)
                continue;

            if(CurrentNode1 == null && CurrentNode2 != null)
                return false;

            if(CurrentNode1 != null && CurrentNode2 == null)
                return false;

            if(CurrentNode2.val != CurrentNode1.val)
                return false;

            Tree1.Push(CurrentNode1.left);
            Tree1.Push(CurrentNode1.right);
            
            Tree2.Push(CurrentNode2.left);
            Tree2.Push(CurrentNode2.right);
        }

        return Tree1.Count == Tree2.Count;
    }
}

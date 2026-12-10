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
    private bool IsSameTree(TreeNode root, TreeNode subRoot)
    {
        var Tree1 = new Queue<TreeNode>();
        TreeNode CurrentNode1 = null;

        var Tree2 = new Queue<TreeNode>();
        TreeNode CurrentNode2 = null;

        Tree1.Enqueue(root);
        Tree2.Enqueue(subRoot);

        while(Tree1.Count > 0)
        {
            CurrentNode1 = Tree1.Dequeue();
            CurrentNode2 = Tree2.Dequeue();

        if(CurrentNode1 == null && CurrentNode2 == null)
            continue;

        if(CurrentNode1 == null && CurrentNode2 != null)
            return false;

        if(CurrentNode1 != null && CurrentNode2 == null)
            return false;

        if(CurrentNode1.val != CurrentNode2.val)
            return false;

            Tree1.Enqueue(CurrentNode1.left);
            Tree1.Enqueue(CurrentNode1.right);

            Tree2.Enqueue(CurrentNode2.left);
            Tree2.Enqueue(CurrentNode2.right);
        }

        return true;
    }

    public bool IsSubtree(TreeNode root, TreeNode subRoot) 
    {
        var Tree = new Queue<TreeNode>();
        TreeNode CurrentNode = null;
        Tree.Enqueue(root);
        while(Tree.Count > 0)
        {
            CurrentNode = Tree.Dequeue();

            if(CurrentNode.val == subRoot.val)
              if(IsSameTree(CurrentNode, subRoot))
                return true;

            if(CurrentNode.left != null)
                Tree.Enqueue(CurrentNode.left);
            if(CurrentNode.right != null)
              Tree.Enqueue(CurrentNode.right);
        }

        return false;
    }
}

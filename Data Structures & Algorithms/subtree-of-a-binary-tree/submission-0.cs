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

    public bool IsSameTree(TreeNode CurrentNode,TreeNode subRoot)
    {
        var Tree = new Stack<TreeNode>();
         TreeNode CurrentNode1 = null;
        
        var SubTree = new Stack<TreeNode>();
         TreeNode CurrentNode2 = null;

         SubTree.Push(subRoot);
         Tree.Push(CurrentNode);

        while(Tree.Count > 0 && SubTree.Count > 0)
        {
            CurrentNode1 = Tree.Pop();
            CurrentNode2 = SubTree.Pop();

            if(CurrentNode1 == null && CurrentNode2 == null)
                continue;

            if(CurrentNode1 != null && CurrentNode2 == null)
                return false;
            else if(CurrentNode1 == null && CurrentNode2 != null)
                return false;

            if(CurrentNode1.val != CurrentNode2.val)
                return false;

            SubTree.Push(CurrentNode2.left);
            SubTree.Push(CurrentNode2.right);

            Tree.Push(CurrentNode1.left);
            Tree.Push(CurrentNode1.right);
        }

        return Tree.Count == SubTree.Count;
    }

    public bool IsSubtree(TreeNode root, TreeNode subRoot)
    {
        if(root == null && subRoot != null)
            return false;
        else if(root != null && subRoot == null)
            return false;

        var Tree = new Stack<TreeNode>();
        TreeNode CurrentNode1 = null;

        Tree.Push(root);

        while(Tree.Count > 0)
        {
            CurrentNode1 = Tree.Pop();

            if(CurrentNode1.val == subRoot.val)
              if(IsSameTree(CurrentNode1, subRoot))
                return true;

            if(CurrentNode1.left != null)
                Tree.Push(CurrentNode1.left);

            if(CurrentNode1.right != null)
             Tree.Push(CurrentNode1.right);
        }

        return false;
    }
}
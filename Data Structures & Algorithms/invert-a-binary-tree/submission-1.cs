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
    public TreeNode InvertTree(TreeNode root)
    {
        if(root == null)
            return root;
            
        var Tree = new Stack<TreeNode>();

        Tree.Push(root);
        TreeNode CurrentNode = null;
        TreeNode TempNode = null;

        while(Tree.Count > 0)
        {
            CurrentNode = Tree.Pop();

            TempNode = CurrentNode.left;
            CurrentNode.left = CurrentNode.right;
            CurrentNode.right = TempNode;

            if(CurrentNode.left != null)
                Tree.Push(CurrentNode.left );
            if(CurrentNode.right != null)
                Tree.Push(CurrentNode.right);

        }

        return root;
    }
}
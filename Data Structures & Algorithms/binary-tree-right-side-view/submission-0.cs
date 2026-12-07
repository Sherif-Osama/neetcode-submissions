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
    public List<int> RightSideView(TreeNode root)
    {
        if(root == null)
            return new List<int>();

        var Tree = new Queue<TreeNode>();
        int NodeNumbers = 0;
        var Result = new List<int>();
        Tree.Enqueue(root);
        TreeNode CurrentNode = null;

        while(Tree.Count > 0)
        {
            NodeNumbers = Tree.Count;

            while(NodeNumbers > 0)
            {
                CurrentNode = Tree.Dequeue();

                if(CurrentNode.left != null)
                    Tree.Enqueue(CurrentNode.left);
                if(CurrentNode.right != null)
                    Tree.Enqueue(CurrentNode.right);
                NodeNumbers--;

                if(NodeNumbers == 0)
                    Result.Add(CurrentNode.val);
            }
        }   

        return Result;
    }
}

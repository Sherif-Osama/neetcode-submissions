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

        var QueueNodes = new Queue<TreeNode>();
        TreeNode TempNode = null;
        TreeNode CurrentNode = null;
         QueueNodes.Enqueue(root);

        while(QueueNodes.Count > 0)
        {
           CurrentNode = QueueNodes.Dequeue();

           TempNode = CurrentNode.left;
           CurrentNode.left = CurrentNode.right;
           CurrentNode.right = TempNode;

           if(CurrentNode.left != null)
            QueueNodes.Enqueue(CurrentNode.left);
        
            if(CurrentNode.right != null)
            QueueNodes.Enqueue(CurrentNode.right);
        }

        return root;
    }
}
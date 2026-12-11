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
    public List<List<int>> LevelOrder(TreeNode root)
    {
        if(root == null)
            return new List<List<int>>();

       var Result = new List<List<int>>();
       List<int> LevelResult = null;
       var Tree = new Queue<TreeNode>();
       int LevelNodes = 0;
       TreeNode CurrentNode = null;

       Tree.Enqueue(root);

       while(Tree.Count > 0)
       {
          LevelNodes = Tree.Count;
          LevelResult = new List<int>();

          while(LevelNodes > 0)
          {
            CurrentNode = Tree.Dequeue();
            LevelResult.Add(CurrentNode.val);

        if(CurrentNode.left != null)
            Tree.Enqueue(CurrentNode.left);

        if(CurrentNode.right != null)
          Tree.Enqueue(CurrentNode.right);

            LevelNodes--;
          }

          Result.Add(LevelResult);


       }

       return Result;
    }
}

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
        else if(root.left == null && root.right == null)
            return new List<List<int>>{new List<int>{1}};

        var Tree = new Queue<TreeNode>();
        Tree.Enqueue(root);
        var Result = new List<List<int>>();
        List<int> NodesLevel = null;
        TreeNode CurrentNode = null;
        int NodesNumber = 0;

        while(Tree.Count > 0)
        {
            NodesNumber = Tree.Count;
            NodesLevel = new List<int>();
            
            while(NodesNumber > 0)
            {
                CurrentNode = Tree.Dequeue();
                NodesLevel.Add(CurrentNode.val);
                NodesNumber--;
                if(CurrentNode.left != null)
                    Tree.Enqueue(CurrentNode.left);
                if(CurrentNode.right != null)
                    Tree.Enqueue(CurrentNode.right);
            }

            Result.Add(NodesLevel);
        }

        return Result;
    }
}

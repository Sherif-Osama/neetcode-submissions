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

public class Codec
{

    // Encodes a tree to a single string.
    public string Serialize(TreeNode root) 
    {
        if(root == null)
            return "";
        
        var Tree = new Queue<TreeNode>();

        TreeNode node = null;

        Tree.Enqueue(root);

        StringBuilder result = new StringBuilder();

        while(Tree.Count > 0)
        {
            node = Tree.Dequeue();

            if(node == null)
            {
                result.Append('n');
                result.Append('E');
                continue;
            }
            
            result.Append(node.val);
            result.Append('E');

            Tree.Enqueue(node.left);
            Tree.Enqueue(node.right);
        }

        result.Length--;
        return result.ToString();
    }

    // Decodes your encoded data to tree.
    public TreeNode Deserialize(string data) 
    {
        if(data.Length == 0)
            return null;

        string[] Values = data.Split('E');
        string LeftValue = "";
        string RightValue = "";
        var TreeBuilder = new Queue<string>(Values);
        var Tree = new Queue<TreeNode>();

        TreeNode node =  null;

        var root = new TreeNode(int.Parse(TreeBuilder.Dequeue()));

        Tree.Enqueue(root);

        while(Tree.Count > 0)
        {
           node = Tree.Dequeue();

           if(TreeBuilder.Count > 0)
              LeftValue = TreeBuilder.Dequeue();
            
            if(LeftValue != "n")
            {
                node.left = new TreeNode(int.Parse(LeftValue));
                Tree.Enqueue(node.left);
            }

            
           if(TreeBuilder.Count > 0)
                RightValue = TreeBuilder.Dequeue();

            if(RightValue != "n")
            {
                node.right = new TreeNode(int.Parse(RightValue));
                Tree.Enqueue(node.right);
            }
        }

        return root;
    }
}
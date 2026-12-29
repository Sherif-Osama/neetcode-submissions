/*
// Definition for a Node.
public class Node {
    public int val;
    public IList<Node> neighbors;

    public Node() {
        val = 0;
        neighbors = new List<Node>();
    }

    public Node(int _val) {
        val = _val;
        neighbors = new List<Node>();
    }

    public Node(int _val, List<Node> _neighbors) {
        val = _val;
        neighbors = _neighbors;
    }
}
*/

public class Solution 
{
    private Dictionary<Node, Node> clonedGraph = null;

    private Node Clone(Node node)
    {
        if(clonedGraph.ContainsKey(node))
            return clonedGraph[node];

        clonedGraph.Add(node, new Node(node.val));

        for(int i = 0; i < node.neighbors.Count; i++)
        {
           clonedGraph[node].neighbors.Add(Clone(node.neighbors[i]));
        }

        return clonedGraph[node];
    }

    public Node CloneGraph(Node node)
    {
        
        if(node == null)
            return null;

        clonedGraph = new Dictionary<Node,Node>();

        return Clone(node);        
    }
}

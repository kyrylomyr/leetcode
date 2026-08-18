namespace CheckSubtree;

public static class CheckSubtree
{
    public static bool ContainsSubtree(Node root1, Node root2)
    {
        if (root2 == null)
        {
            return true;
        }

        return SearchForRoot(root1, root2);
    }

    private static bool SearchForRoot(Node? node1, Node root2)
    {
        if (node1 == null)
        {
            return false;
        }

        if (node1.Value == root2.Value && AreTreesEqual(node1, root2))
        {
            return true;
        }

        return SearchForRoot(node1.Left, root2) || SearchForRoot(node1.Right, root2);
    }

    private static bool AreTreesEqual(Node? node1, Node? node2)
    {
        if (node1 == null && node2 == null)
        {
            return true;
        }

        if (node1 == null || node2 == null)
        {
            return false;
        }

        if (node1.Value != node2.Value)
        {
            return false;
        }

        return AreTreesEqual(node1.Left, node2.Left) && AreTreesEqual(node1.Right, node2.Right);
    }
}

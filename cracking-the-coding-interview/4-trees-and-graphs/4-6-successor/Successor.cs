namespace Successor;

public static class Successor
{
    public static Node<T>? FindSuccessor<T>(Node<T> currentNode)
    {
        if (currentNode == null)
        {
            throw new ArgumentNullException(nameof(currentNode));
        }

        if (currentNode.Right != null)
        {
            return FindLeftMostChild(currentNode.Right);
        }

        var node = currentNode;
        var parent = node.Parent;

        while (parent != null && node == parent.Right)
        {
            node = parent;
            parent = node.Parent;
        }

        return parent;
    }

    private static Node<T>? FindLeftMostChild<T>(Node<T> node)
    {
        while (node.Left != null)
        {
            node = node.Left;
        }

        return node;
    }
}

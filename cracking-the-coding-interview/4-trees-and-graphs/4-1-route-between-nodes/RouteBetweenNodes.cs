namespace RouteBetweenNodes;

public static class RouteBetweenNodes
{
    public static bool HasRoute<T>(Node<T> fromNode, Node<T> toNode)
    {
        if (fromNode == null)
        {
            throw new ArgumentNullException(nameof(fromNode));
        }

        if (toNode == null)
        {
            throw new ArgumentNullException(nameof(toNode));
        }

        var checkedNodes = new HashSet<Node<T>>();

        var queue = new Queue<Node<T>>();
        queue.Enqueue(fromNode);

        while (queue.Count > 0)
        {
            var currentNode = queue.Dequeue();
            if (currentNode == toNode)
            {
                return true;
            }

            if (checkedNodes.Contains(currentNode))
            {
                continue;
            }

            checkedNodes.Add(currentNode);
            foreach (var childNode in currentNode.Children)
            {
                queue.Enqueue(childNode);
            }
        }

        return false;
    }
}

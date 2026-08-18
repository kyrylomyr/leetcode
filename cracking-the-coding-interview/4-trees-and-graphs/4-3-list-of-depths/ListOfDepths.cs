namespace ListOfDepths;

public static class ListOfDepths
{
    public static IList<LinkedList<Node<T>>> Build<T>(Node<T> root)
    {
        if (root == null)
        {
            throw new ArgumentNullException(nameof(root));
        }

        var result = new List<LinkedList<Node<T>>>();

        var currentDepth = new LinkedList<Node<T>>();
        currentDepth.AddLast(root);

        result.Add(currentDepth);

        while (currentDepth.Count > 0)
        {
            var nextDepth = new LinkedList<Node<T>>();

            foreach (var node in currentDepth)
            {
                if (node.Left != null)
                {
                    nextDepth.AddLast(node.Left);
                }

                if (node.Right != null)
                {
                    nextDepth.AddLast(node.Right);
                }
            }

            if (nextDepth.Any())
            {
                result.Add(nextDepth);
            }

            currentDepth = nextDepth;
        }

        return result;
    }
}

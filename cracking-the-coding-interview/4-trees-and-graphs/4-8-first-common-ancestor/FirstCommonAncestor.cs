namespace FirstCommonAncestor;

public static class FirstCommonAncestor
{
    public static Node<T>? Find<T>(Node<T> root, Node<T> firstChild, Node<T> secondChild)
    {
        if (root == null)
        {
            throw new ArgumentNullException(nameof(root));
        }

        if (firstChild == null)
        {
            throw new ArgumentNullException(nameof(firstChild));
        }

        if (secondChild == null)
        {
            throw new ArgumentNullException(nameof(secondChild));
        }

        if (firstChild == secondChild)
        {
            return firstChild;
        }

        var result = FindAncestor<T>(root, firstChild, secondChild);
        return result.Ancestor != null ? result.Ancestor : null;
    }

    private static Result<T> FindAncestor<T>(Node<T>? root, Node<T> firstChild, Node<T> secondChild)
    {
        if (root == null)
        {
            return new Result<T>(null, null);
        }

        var leftResult = FindAncestor(root.Left, firstChild, secondChild);
        if (leftResult.Ancestor != null)
        {
            return leftResult;
        }

        var rightResult = FindAncestor(root.Right, firstChild, secondChild);
        if (rightResult.Ancestor != null)
        {
            return rightResult;
        }

        if (leftResult.Child != null && rightResult.Child != null)
        {
            return new Result<T>(root, null);
        }

        if (leftResult.Child != null && (root == firstChild || root == secondChild))
        {
            return new Result<T>(root, null);
        }

        if (rightResult.Child != null && (root == firstChild || root == secondChild))
        {
            return new Result<T>(root, null);
        }

        if (leftResult.Child != null)
        {
            return new Result<T>(null, leftResult.Child);
        }

        if (rightResult.Child != null)
        {
            return new Result<T>(null, rightResult.Child);
        }

        if (root == firstChild || root == secondChild)
        {
            return new Result<T>(null, root);
        }

        return new Result<T>(null, null);
    }

    private record Result<T>(Node<T>? Ancestor, Node<T>? Child);
}

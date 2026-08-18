namespace CheckBalanced;

public static class CheckBalanced
{
    public static bool CheckTree<T>(Node<T> root)
    {
        if (root == null)
        {
            throw new ArgumentNullException(nameof(root));
        }

        try
        {
            Check(root);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static int Check<T>(Node<T>? node)
    {
        if (node == null)
        {
            return 0;
        }

        var leftHeight = Check(node.Left);
        var rightHeight = Check(node.Right);

        if (Math.Abs(leftHeight - rightHeight) > 1)
        {
            throw new Exception("Not balanced");
        }

        return Math.Max(leftHeight, rightHeight) + 1;
    }
}

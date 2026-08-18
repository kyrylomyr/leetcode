namespace ValidateBst;

public static class ValidateBst
{
    public static bool Validate(Node root)
    {
        if (root == null)
        {
            throw new ArgumentNullException(nameof(root));
        }

        try
        {
            Validate(root, int.MinValue, int.MaxValue);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static void Validate(Node? node, int left, int right)
    {
        if (node == null)
        {
            return;
        }

        if (node.Value <= left || node.Value > right)
        {
            throw new Exception("Invalid BST");
        }

        Validate(node.Left, left, node.Value);
        Validate(node.Right, node.Value, right);
    }
}

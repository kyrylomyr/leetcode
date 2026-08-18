namespace PathsWithSum;

public static class PathsWithSum
{
    public static int Count(Node root, int targetSum)
    {
        if (root == null)
        {
            throw new ArgumentNullException(nameof(root));
        }

        var lookupCounts = new Dictionary<int, int>();
        return Count(root, targetSum, 0, lookupCounts);
    }

    private static int Count(
        Node? node,
        int targetSum,
        int currentSum,
        Dictionary<int, int> lookupCounts)
    {
        if (node == null)
        {
            return 0;
        }

        currentSum += node.Value;

        var count = currentSum == targetSum ? 1 : 0;

        var lookupSum = currentSum - targetSum;
        if (lookupCounts.TryGetValue(lookupSum, out var lookupCount))
        {
            count += lookupCount;
        }

        lookupCounts.Inc(currentSum);
        count += Count(node.Left, targetSum, currentSum, lookupCounts);
        count += Count(node.Right, targetSum, currentSum, lookupCounts);
        lookupCounts.Dec(currentSum);

        return count;
    }

    private static void Inc(this Dictionary<int, int> lookupCounts, int key) => lookupCounts.Change(key, 1);
    
    private static void Dec(this Dictionary<int, int> lookupCounts, int key) => lookupCounts.Change(key, -1);

    private static void Change(this Dictionary<int, int> lookupCounts, int key, int delta)
    {
        if (lookupCounts.TryGetValue(key, out var count))
        {
            var newValue = count + delta;
            if (newValue == 0)
            {
                lookupCounts.Remove(key);
            }
            else
            {
                lookupCounts[key] = newValue;
            }
        }
        else
        {
            lookupCounts[key] = delta;
        }
    }
}

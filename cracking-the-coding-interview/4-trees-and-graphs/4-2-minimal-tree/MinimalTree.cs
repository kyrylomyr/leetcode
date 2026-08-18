namespace MinimalTree;

public static class MinimalTree
{
    public static Node? BuildFromSortedArray(int[] sortedArray)
    {
        if (sortedArray == null)
        {
            throw new ArgumentNullException(nameof(sortedArray));
        }

        if (sortedArray.Length == 0)
        {
            return null;
        }

        return BuildFromSubarray(sortedArray, 0, sortedArray.Length - 1);
    }

    private static Node? BuildFromSubarray(int[] sortedArray, int startIndex, int endIndex)
    {
        if (startIndex > endIndex)
        {
            return null;
        }

        var middleIndex = (startIndex + endIndex) / 2;
        return new Node
        {
            Value = sortedArray[middleIndex],
            Left = BuildFromSubarray(sortedArray, startIndex, middleIndex - 1),
            Right = BuildFromSubarray(sortedArray, middleIndex + 1, endIndex)
        };
    }
}

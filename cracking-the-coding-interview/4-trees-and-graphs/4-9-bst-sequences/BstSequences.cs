namespace BstSequences;

public static class BstSequences
{
    public static IEnumerable<LinkedList<int>> GenerateSequences(Node root)
    {
        if (root == null)
        {
            throw new ArgumentNullException(nameof(root));
        }

        return Generate(root);
    }

    private static IEnumerable<LinkedList<int>> Generate(Node? node)
    {
        var result = new List<LinkedList<int>>();

        if (node == null)
        {
            result.Add(new LinkedList<int>());
            return result;
        }

        var prefix = new LinkedList<int>();
        prefix.AddLast(node.Value);

        var leftSequences = Generate(node.Left);
        var rightSequences = Generate(node.Right);

        foreach (var left in leftSequences)
            foreach (var right in rightSequences)
            {
                var sequences = new List<LinkedList<int>>();
                GenerateCombinations(sequences, prefix, left, right);
                result.AddRange(sequences);
            }

        return result;
    }

    private static void GenerateCombinations(
        List<LinkedList<int>> sequences,
        LinkedList<int> prefix,
        LinkedList<int> first,
        LinkedList<int> second)
    {
        if (first.Count == 0 || second.Count == 0)
        {
            var result = new LinkedList<int>();
            result.AppendRange(prefix);
            result.AppendRange(first);
            result.AppendRange(second);
            sequences.Add(result);
            return;
        }

        prefix.AddLast(first.First());
        first.RemoveFirst();
        GenerateCombinations(sequences, prefix, first, second);
        first.AddFirst(prefix.Last());
        prefix.RemoveLast();

        prefix.AddLast(second.First());
        second.RemoveFirst();
        GenerateCombinations(sequences, prefix, first, second);
        second.AddFirst(prefix.Last());
        prefix.RemoveLast();
    }

    public static void AppendRange<T>(this LinkedList<T> list, IEnumerable<T> items)
    {
        foreach (T item in items)
        {
            list.AddLast(item);
        }
    }
}

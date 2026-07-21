public class Solution
{
    // O(N)
    private IDictionary<char, int> GatherOccurrences(string input)
    {
        var occurrences = new Dictionary<char, int>();
        foreach (var c in input)
        {
            if (occurrences.ContainsKey(c))
            {
                occurrences[c]++;
            }
            else
            {
                occurrences[c] = 1;
            }
        }

        return occurrences;
    }

    // O(N)
    private StringBuilder RebuildString(string order, IDictionary<char, int> occurrences, int size)
    {
        var builder = new StringBuilder(size);
        foreach (var c in order)
        {
            if (occurrences.ContainsKey(c))
            {
                for (var i = 0; i < occurrences[c]; i++)
                {
                    builder.Append(c);
                }

                occurrences.Remove(c);
            }
        }

        foreach (var c in occurrences.Keys)
        {
            for (var i = 0; i < occurrences[c]; i++)
            {
                builder.Append(c);
            }
        }

        return builder;
    }

    // O(N)
    public string CustomSortString(string order, string s)
    {
        if (string.IsNullOrEmpty(s) || string.IsNullOrEmpty(order))
        {
            return s;
        }

        var occurrences = GatherOccurrences(s);
        var builder = RebuildString(order, occurrences, s.Length);

        return builder.ToString();
    }
}

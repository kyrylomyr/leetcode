public class Solution
{
    private class IntervalComparer : IComparer<int[]>
    {
        public int Compare(int[] x, int[] y)
        {
            if (x[0] < y[0])
            {
                return -1;
            }

            if (x[0] > y[0])
            {
                return 1;
            }

            return 0;
        }
    }

    private IEnumerable<int[]> MergeSorted(int[][] intervals)
    {
        var current = intervals[0];

        for (var i = 1; i < intervals.Length; i++)
        {
            var interval = intervals[i];

            if (interval[0] <= current[1])
            {
                if (interval[1] > current[1])
                {
                    current[1] = interval[1];
                }

                continue;
            }
            else
            {
                yield return current;
                current = interval;
            }
        }

        yield return current;
    }

    // O(N*logN)
    public int[][] Merge(int[][] intervals)
    {
        if (intervals.Length <= 1)
        {
            return intervals;
        }

        Array.Sort(intervals, new IntervalComparer());

        return MergeSorted(intervals).ToArray();
    }
}

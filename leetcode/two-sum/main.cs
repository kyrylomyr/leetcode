using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        var dict = new ConcurrentDictionary<int, List<int>>();

        // O(N)
        for (var i = 0; i < nums.Length; i++)
        {
            var n = nums[i];
            dict[n] = dict.AddOrUpdate(n, [i], (k, indexes) => [.. indexes, i]);
        }

        // O(N)
        for (var i = 0; i < nums.Length; i++)
        {
            var first = nums[i];
            var second = target - first;

            if (dict.TryGetValue(second, out var indexes))
            {
                if (first == second && indexes.Count == 1)
                {
                    continue;
                }

                return [i, indexes.Last()];
            }
        }

        return [-1];
    }
}

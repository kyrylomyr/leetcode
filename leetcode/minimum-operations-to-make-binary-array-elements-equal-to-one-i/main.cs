public class Solution
{
    // O(N)
    public int MinOperations(int[] nums)
    {
        var operations = 0;

        for (var i = 0; i <= nums.Length - 3; i++)
        {
            if (nums[i] == 1)
            {
                continue;
            }

            nums[i] = 1;
            nums[i + 1] ^= 1;
            nums[i + 2] ^= 1;

            operations++;
        }

        if (nums[^2] == 0 || nums[^1] == 0)
        {
            return -1;
        }

        return operations;
    }
}

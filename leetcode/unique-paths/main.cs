public class Solution
{
    public int UniquePaths(int m, int n)
    {
        var field = new int[m, n];
        field[0, 0] = 1;

        for (var y = 0; y < n; y++)
        for (var x = 0; x < m; x++)
        {
            if (x == 0 && y == 0)
            {
                field[x, y] = 1;
                continue;
            }

            field[x, y] = (y > 0 ? field[x, y - 1] : 0) + (x > 0 ? field[x - 1, y] : 0);
        }

        return field[m - 1, n - 1];
    }
}

using System.Text;

public class Solution
{
    public string LongestPalindrome(string s)
    {
        var begin = 0;
        var end = 0;

        for (var i = 0; i < s.Length; i++)
        for (var j = 0; j <= 1; j++)
        {
            var left = i;
            var right = i + j;
            while (left >= 0 && right <= s.Length - 1)
            {
                if (s[left] == s[right])
                {
                    left--;
                    right++;
                }
                else
                {
                    break;
                }
            }

            left++;
            right--;

            if (right - left > end - begin)
            {
                begin = left;
                end = right;
            }
        }

        return s[begin..(end + 1)];
    }

    private bool IsPalindrome(ReadOnlySpan<char> word)
    {
        if (word.Length <= 1)
        {
            return true;
        }

        var left = 0;
        var right = word.Length - 1;

        while (left < right)
        {
            if (word[left] != word[right])
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }
}

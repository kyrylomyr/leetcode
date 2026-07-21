public class Solution
{
    public string DecodeString(string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return s;
        }

        var text = Decode(s.AsSpan(), out var _);
        return text.ToString();
    }

    private StringBuilder Decode(ReadOnlySpan<char> str, out int shifted)
    {
        var fragment = new StringBuilder(str.Length);

        int count = 0;
        char prev = 'a';

        for (var i = 0; i < str.Length; i++)
        {
            var c = str[i];

            if (c == '[')
            {
                var pattern = Decode(str[(i + 1)..], out var shift);

                for (var j = 0; j < count; j++)
                {
                    fragment.Append(pattern);
                }

                count = 0;
                i += shift + 1;
            }
            else if (c == ']')
            {
                shifted = i;
                return fragment;
            }
            else if (char.IsDigit(c))
            {
                count = count * 10 + (c - '0');
            }
            else if (char.IsLetter(c))
            {
                fragment.Append(c);
            }

            prev = c;
        }

        shifted = str.Length;
        return fragment;
    }
}

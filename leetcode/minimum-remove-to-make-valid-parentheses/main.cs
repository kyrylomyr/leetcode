using System.Text;

public class Solution
{
    public string MinRemoveToMakeValid(string s)
    {
        var buffer = new StringBuilder();

        var balance = 0;
        var stack = new Stack<int>();

        var j = 0;
        for (var i = 0; i < s.Length; i++, j++)
        {
            var c = s[i];
            if (c == '(')
            {
                balance++;
                stack.Push(j);
                buffer.Append(c);
            }
            else if (c == ')')
            {
                if (balance > 0)
                {
                    balance--;
                    stack.Pop();
                    buffer.Append(c);
                }
                else
                {
                    j--;
                }
            }
            else
            {
                buffer.Append(c);
            }
        }

        while (stack.Count > 0)
        {
            var i = stack.Pop();
            buffer.Remove(i, 1);
        }

        return buffer.ToString();
    }
}

namespace SortStack;

public static class SortStack
{
    public static void Sort(Stack<int> stack)
    {
        var tempStack = new Stack<int>();

        while (stack.Count > 0)
        {
            var temp = stack.Pop();
            while (tempStack.Count > 0 && tempStack.Peek() > temp)
            {
                stack.Push(tempStack.Pop());
            }

            tempStack.Push(temp);
        }
        
        while (tempStack.Count > 0)
        {
            stack.Push(tempStack.Pop());
        }
    }
}
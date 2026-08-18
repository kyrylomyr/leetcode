namespace StackMin;

public sealed class StackMin
{
    private readonly Stack<int> items = new Stack<int>();
    private readonly Stack<int> mins = new Stack<int>();

    public void Push(int item)
    {
        items.Push(item);
        if (!mins.Any() || item <= mins.Peek())
        {
            mins.Push(item);
        }
    }

    public int Pop()
    {
        var item = items.Pop();
        if (item == mins.Peek())
        {
            mins.Pop();
        }

        return item;
    }

    public int Peek() => items.Peek();

    public bool IsEmpty() => items.Count == 0;

    public int Min()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Stack is empty");
        }

        return mins.Peek();
    }
}
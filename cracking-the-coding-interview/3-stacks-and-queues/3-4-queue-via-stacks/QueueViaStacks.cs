namespace QueueViaStacks;

public sealed class QueueViaStacks<T>
{
    private readonly Stack<T> frontStack = new Stack<T>();
    private readonly Stack<T> backStack = new Stack<T>();

    public void Enqueue(T item) => frontStack.Push(item);

    public T Dequeue()
    {
        if (Count() == 0)
        {
            throw new InvalidOperationException("Queue is empty");
        }

        if (backStack.Count == 0)
        {
            MoveFrontToBack();
        }

        return backStack.Pop();
    }

    public int Count() => frontStack.Count + backStack.Count;

    private void MoveFrontToBack()
    {
        while (frontStack.Count > 0)
        {
            backStack.Push(frontStack.Pop());
        }
    }
}
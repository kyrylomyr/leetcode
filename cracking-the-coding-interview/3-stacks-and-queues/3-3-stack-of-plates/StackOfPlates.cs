namespace StackOfPlates;

public sealed class StackOfPlates<T>
{
    private readonly int maxStackCapacity;
    private readonly List<Stack<T>> stacks = new List<Stack<T>>();

    public StackOfPlates(int maxStackCapacity)
    {
        if (maxStackCapacity <= 0)
        {
            throw new ArgumentException("Must be greater than 0", nameof(maxStackCapacity));
        }

        this.maxStackCapacity = maxStackCapacity;
    }

    public void Push(T item)
    {
        var stack = GetCurrentStack();
        if (stack == null || IsStackFull(stack))
        {
            var newStack = new Stack<T>();
            stacks.Add(newStack);

            newStack.Push(item);
        }
        else
        {
            stack.Push(item);
        }
    }

    public T Pop()
    {
        ValidateNotEmpty();

        var stack = GetCurrentStack()!;
        var item = stack.Pop();
    
        HandleEmptyStack(stack);

        return item;
    }

    public T Peek()
    {
        ValidateNotEmpty();

        var stack = GetCurrentStack()!;
        return stack.Peek();
    }

    public T PopAt(int index)
    {
        ValidateNotEmpty();

        var stack = stacks[index];
        var item = stack.Pop();

        HandleEmptyStack(stack);

        return item;
    }

    public bool IsEmpty() => !stacks.Any();

    public int GetStacksCount() => stacks.Count;

    private void ValidateNotEmpty()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Stack is empty");
        }
    }

    private Stack<T>? GetCurrentStack() => stacks.LastOrDefault();

    private bool IsStackFull(Stack<T> stack) => stack.Count == maxStackCapacity;

    private void HandleEmptyStack(Stack<T> stack)
    {
        if (stack.Count == 0)
        {
            stacks.Remove(stack);
        }
    }
}
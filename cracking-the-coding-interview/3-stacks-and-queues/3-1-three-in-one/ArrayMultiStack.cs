namespace ThreeInOne;

public sealed class ArrayMultiStack<T>
{
    private readonly int[] heads;
    private readonly int[] tails;

    private T?[] items;

    public ArrayMultiStack(int singleStackSize, int numberOfStacks)
    {
        if (singleStackSize <= 0)
        {
            throw new ArgumentException("The stack size must be a positive number", nameof(singleStackSize));
        }

        if (numberOfStacks <= 0)
        {
            throw new ArgumentException("Number of stacks must be a positive number", nameof(numberOfStacks));
        }

        items = new T?[singleStackSize * numberOfStacks];
        heads = new int[numberOfStacks];
        tails = new int[numberOfStacks];

        foreach (var stack in Enumerable.Range(0, numberOfStacks))
        {
            heads[stack] = tails[stack] = stack * singleStackSize;
        }
    }

    public void Push(T? item, int stack)
    {
        ValidateStackNumber(stack);
        PrepareFreeSpace(stack);

        items[tails[stack]++] = item;
    }

    public T? Pop(int stack)
    {
        ValidateStackNumber(stack);
        ValidateNotEmpty(stack);

        var lastItemPosition = --tails[stack];
        var item = items[lastItemPosition];
        items[lastItemPosition] = default(T);

        return item;
    }

    public T? Peek(int stack)
    {
        ValidateStackNumber(stack);
        ValidateNotEmpty(stack);

        return items[tails[stack] - 1];
    }

    public bool IsEmpty(int stack)
    {
        ValidateStackNumber(stack);
        return GetSize(stack) == 0;
    }

    private void ValidateStackNumber(int stack)
    {
        if (stack < 0 || stack >= heads.Length)
        {
            throw new IndexOutOfRangeException($"Stack number must be between 0 and {heads.Length - 1}");
        }
    }

    private void ValidateNotEmpty(int stack)
    {
        if (IsEmpty(stack))
        {
            throw new InvalidOperationException("Stack is empty");
        }
    }

    private void PrepareFreeSpace(int stack)
    {
        if ((stack < heads.Length - 1 && tails[stack] == heads[stack + 1]) || tails[stack] == items.Length)
        {
            ExtendStack(stack);
        }
    }

    private void ExtendStack(int stack)
    {
        var size = GetSize(stack);
        var newItems = new T?[items.Length + size];

        Array.Copy(items, 0, newItems, 0, tails[stack]);
        Array.Copy(items, tails[stack], newItems, tails[stack] + size, items.Length - tails[stack]);

        items = newItems;

        for (var i = stack + 1; i < heads.Length; i++)
        {
            heads[i] += size;
            tails[i] += size;
        }
    }

    private int GetSize(int stack) => tails[stack] - heads[stack];
}

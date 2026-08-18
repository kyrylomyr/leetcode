using System.Collections;

public class CircularArray<T> : IEnumerable<T?>
{
    private readonly T?[] items;

    private int head = 0;

    public CircularArray(int length) => items = new T[length];

    public T? this[int index]
    {
        get
        {
            var internalIndex = GetInternalIndex(index);
            return items[internalIndex];
        }

        set
        {
            var internalIndex = GetInternalIndex(index);
            items[internalIndex] = value;
        }
    }

    public void Rotate(int itemsCount)
    {
        head = (items.Length - itemsCount % items.Length) % items.Length;
    }

    public IEnumerator<T?> GetEnumerator()
    {
        var enumerationItems = GetEnumerationItems();
        return new CircularArrayEnumerator(enumerationItems);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        var enumerationItems = GetEnumerationItems();
        return new CircularArrayEnumerator(enumerationItems);
    }

    private int GetInternalIndex(int index)
    {
        if (index < 0 || index >= items.Length)
        {
            throw new IndexOutOfRangeException();
        }

        return (head + index) % items.Length;
    }

    private T?[] GetEnumerationItems()
    {
        var enumerationItems = new T?[items.Length];
        for (var i = 0; i < items.Length; i++)
        {
            enumerationItems[i] = this[i];
        }

        return enumerationItems;
    }

    private class CircularArrayEnumerator : IEnumerator<T?>
    {
        public readonly T?[] items;

        int position = -1;

        public CircularArrayEnumerator(T?[] items) => this.items = items;

        public bool MoveNext()
        {
            position++;
            return (position < items.Length);
        }

        public void Reset() => position = -1;

        public void Dispose()
        {
            // Nothing to dispose
        }

        public object? Current
        {
            get => ((IEnumerator<T>)this).Current;
        }

        T? IEnumerator<T?>.Current
        {
            get
            {
                try
                {
                    return items[position];
                }
                catch (IndexOutOfRangeException)
                {
                    throw new InvalidOperationException();
                }
            }
        }
    }
}
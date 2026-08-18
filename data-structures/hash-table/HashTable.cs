using System.Diagnostics;

namespace HashTable;

public sealed class HashTable<TKey, TValue>
{
    private ArrayItem[] hashArray = new ArrayItem[1];

    public TValue this[TKey key]
    {
        get => GetValue(key);
        set => SetValue(key, value);
    }

    private TValue GetValue(TKey key)
    {
        if (key == null)
        {
            throw new ArgumentNullException(nameof(key));
        }

        var startIndex = GetHash(key) % hashArray.Length;
        var index = startIndex;

        do
        {
            var item = hashArray[index];
            if (item != null && item.Key!.Equals(key))
            {
                return item.Value;
            }

            index++;
            index %= hashArray.Length;
        } while (index != startIndex);

        throw new ArgumentException("Item with provided key doesn't exist", nameof(key));
    }

    private void SetValue(TKey key, TValue value)
    {
        if (key == null)
        {
            throw new ArgumentNullException(nameof(key));
        }

        var item = new ArrayItem(key, value);
        if (PutItem(hashArray, item))
        {
            return;
        }

        ExtendHashArray();
        if (!PutItem(hashArray, item))
        {
            throw new InvalidOperationException("Something went wrong");
        }
    }

    private void ExtendHashArray()
    {
        var extendedHashArray = new ArrayItem[hashArray.Length * 2];

        foreach (var item in hashArray.Where(x => x != null))
        {
            if (!PutItem(extendedHashArray, item))
            {
                throw new InvalidOperationException("Something went wrong");
            }
        }

        hashArray = extendedHashArray;
    }

    private static bool PutItem(ArrayItem[] array, ArrayItem item)
    {
        var startIndex = item.KeyHash % array.Length;
        var index = startIndex;

        do
        {
            if (array[index] == null)
            {
                array[index] = item;
                return true;
            }

            index++;
            index %= array.Length;
        } while (index != startIndex);

        return false;
    }

    private static int GetHash(object obj) => obj.GetHashCode() & int.MaxValue;

    [DebuggerDisplay("[{Key}] {Value}")]
    private class ArrayItem
    {
        public ArrayItem(TKey key, TValue value)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            Key = key;
            Value = value;
            KeyHash = GetHash(key);
        }

        public TKey Key { get; }

        public TValue Value { get; }

        public int KeyHash { get; }
    }
}

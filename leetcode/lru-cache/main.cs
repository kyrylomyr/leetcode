public class LRUCache(int capacity)
{
    private readonly Dictionary<int, DataItem> data = new(capacity);

    private AgeNode? head = null;
    private AgeNode? tail = null;

    public int Get(int key)
    {
        if (data.TryGetValue(key, out var item))
        {
            MoveToHead(item.AgeNode);
            return item.Value;
        }

        return -1;
    }

    public void Put(int key, int value)
    {
        if (data.TryGetValue(key, out var item))
        {
            item.Value = value;
            MoveToHead(item.AgeNode);
        }
        else
        {
            var node = new AgeNode { Key = key };
            item = new DataItem { Value = value, AgeNode = node };

            if (data.Count == capacity)
            {
                data.Remove(tail!.Key);
                DropTail();
            }

            data[key] = item;
            AddHead(node);
        }
    }

    private void MoveToHead(AgeNode node)
    {
        if (head == node)
        {
            return;
        }

        if (tail == node)
        {
            tail = node.Prev;
            tail!.Next = null;
        }
        else
        {
            node.Prev!.Next = node.Next;
            node.Next!.Prev = node.Prev;
        }

        node.Prev = null;
        node.Next = head;
        head!.Prev = node;

        head = node;
    }

    private void AddHead(AgeNode newHead)
    {
        if (head == null)
        {
            tail = newHead;
        }
        else
        {
            newHead.Next = head;
            head.Prev = newHead;
        }

        head = newHead;
    }

    private void DropTail()
    {
        if (head == tail)
        {
            head = null;
            tail = null;
        }
        else
        {
            var oldTail = tail!;
            var newTail = oldTail.Prev!;

            newTail.Next = null;
            tail = newTail;

            oldTail.Prev = null;
            oldTail.Next = null;
        }
    }

    private class DataItem
    {
        public required int Value { get; set; }
        public required AgeNode AgeNode { get; set; }
    };

    private class AgeNode
    {
        public required int Key { get; set; }
        public AgeNode? Prev { get; set; }
        public AgeNode? Next { get; set; }
    };
}

/**
 * Your LRUCache object will be instantiated and called as such:
 * LRUCache obj = new LRUCache(capacity);
 * int param_1 = obj.Get(key);
 * obj.Put(key,value);
 */

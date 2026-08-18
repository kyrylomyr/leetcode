namespace RandomNode;

public class Node<T> where T : IComparable<T>
{
    private static Random random = new Random();

    public Node(T value)
    {
        Value = value ?? throw new ArgumentNullException();
        Size = 1;
    }

    public T Value { get; private set; }

    public Node<T>? Left { get; private set; }

    public Node<T>? Right { get; private set; }

    public int Size { get; private set; }

    public void Insert(T value)
    {
        if (value == null)
        {
            throw new ArgumentNullException();
        }

        if (value.CompareTo(Value) <= 0)
        {
            if (Left == null)
            {
                Left = new Node<T>(value);
            }
            else
            {
                Left.Insert(value);
            }
        }
        else
        {
            if (Right == null)
            {
                Right = new Node<T>(value);
            }
            else
            {
                Right.Insert(value);
            }
        }

        Size++;
    }

    public Node<T>? Find(T value)
    {
        if (value == null)
        {
            throw new ArgumentNullException();
        }

        return value.CompareTo(Value) switch
        {
            0 => this,
            < 0 => Left?.Find(value),
            _ => Right?.Find(value)
        };
    }

    public Node<T>? Delete(T value)
    {
        if (value == null)
        {
            throw new ArgumentNullException();
        }

        if (value.CompareTo(Value) < 0)
        {
            if (Left != null)
            {
                Left = Left.Delete(value);
                Size--;
            }
        }
        else if (value.CompareTo(Value) > 0)
        {
            if (Right != null)
            {
                Right = Right.Delete(value);
                Size--;
            }
        }
        else
        {
            if (Left == null && Right == null)
            {
                return null;
            }

            Size--;

            if (Left == null)
            {
                return Right;
            }

            if (Right == null)
            {
                return Left;
            }

            var min = Right.Min();
            Value = min;
            Right = Right.Delete(min);
        }

        return this;
    }

    public T Min() => Left != null ? Left.Min() : Value;

    public Node<T> GetRandomNode()
    {
        var randomNum = random.Next(Size);
        return GetNodeByIndex(randomNum);
    }

    internal Node<T> GetNodeByIndex(int index)
    {
        var leftSize = Left?.Size ?? 0;
        
        if (index < leftSize)
        {
            return Left!.GetNodeByIndex(index);
        }

        if (index == leftSize)
        {
            return this;
        }

        return Right!.GetNodeByIndex(index - leftSize - 1);
    }
}
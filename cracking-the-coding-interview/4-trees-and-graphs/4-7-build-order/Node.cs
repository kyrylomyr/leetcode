namespace BuildOrder;

public record Node<T>
{
    public Node(T value)
    {
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    public T Value { get; private set; }

    public List<Node<T>> Nodes { get; init; } = new List<Node<T>>();
}
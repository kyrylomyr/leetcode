namespace Successor;

public record Node<T>
{
    public T? Value { get; init; }

    public Node<T>? Parent { get; set; }

    public Node<T>? Left { get; set; }

    public Node<T>? Right { get; set; }
}
namespace CheckBalanced;

public record Node<T>
{
    public T? Value { get; init; }

    public Node<T>? Left { get; init; }

    public Node<T>? Right { get; init; }
}
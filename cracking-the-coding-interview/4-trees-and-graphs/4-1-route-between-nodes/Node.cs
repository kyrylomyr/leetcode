namespace RouteBetweenNodes;

public record Node<T>
{
    public T? Value { get; init; }

    public IList<Node<T>> Children { get; init; } = new List<Node<T>>();
}
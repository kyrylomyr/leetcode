namespace MinimalTree;

public record Node
{
    public int? Value { get; init; }

    public Node? Left { get; init; }

    public Node? Right { get; init; }
}
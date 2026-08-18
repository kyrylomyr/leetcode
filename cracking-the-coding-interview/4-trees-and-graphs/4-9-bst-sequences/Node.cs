namespace BstSequences;

public record Node(int Value)
{
    public Node? Left { get; set; }

    public Node? Right { get; set; }
}
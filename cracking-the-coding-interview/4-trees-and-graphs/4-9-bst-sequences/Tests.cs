using FluentAssertions;
using NUnit.Framework;

namespace BstSequences;

[TestFixture]
public class Tests
{
    [Test]
    public void GenerateSequences_When_root_is_null_Should_throw_ArgumentNullException()
    {
        Action act = () => BstSequences.GenerateSequences(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void GenerateSequences_When_simple_tree_Should_return_expected_sequences()
    {
        var root = new Node(2);
        root.Left = new Node(1);
        root.Right = new Node(3);

        var result = BstSequences.GenerateSequences(root);

        result.Should().BeEquivalentTo(
            new[]
            {
                new LinkedList<int>(new[] { 2, 1, 3 }),
                new LinkedList<int>(new[] { 2, 3, 1 })
            },
            options => options.WithStrictOrdering());
    }

    [Test]
    public void GenerateSequences_When_single_node_Should_return_expected_sequences()
    {
        var root = new Node(1);

        var result = BstSequences.GenerateSequences(root);

        result.Should().BeEquivalentTo(
            new[]
            {
                new LinkedList<int>(new[] { 1 })
            });
    }
}
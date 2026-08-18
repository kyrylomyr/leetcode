using FluentAssertions;
using NUnit.Framework;

namespace CheckSubtree;

[TestFixture]
public class Tests
{
    [Test]
    public void ContainsSubtree_When_both_trees_are_null_should_return_true()
    {
        var result = CheckSubtree.ContainsSubtree(null!, null!);
        result.Should().BeTrue();
    }

    [Test]
    public void ContainsSubtree_When_big_tree_is_null_should_return_false()
    {
        var result = CheckSubtree.ContainsSubtree(null!, new Node(1));
        result.Should().BeFalse();
    }

    [Test]
    public void ContainsSubtree_When_small_tree_is_null_should_return_true()
    {
        var result = CheckSubtree.ContainsSubtree(new Node(1), null!);
        result.Should().BeTrue();
    }

    [Test]
    public void ContainsSubtree_When_small_tree_is_not_subtree_Should_return_false()
    {
        var root1 = new Node(1);
        root1.Left = new Node(2);
        root1.Right = new Node(3);

        var root2 = new Node(4);

        var result = CheckSubtree.ContainsSubtree(root1, root2);

        result.Should().BeFalse();
    }

    [Test]
    public void ContainsSubtree_When_small_tree_is_subtree_Should_return_true()
    {
        var root1 = new Node(1);
        var node12 = new Node(2);
        var node13 = new Node(3);
        var node14 = new Node(4);
        var node15 = new Node(5);

        root1.Left = node12;
        root1.Right = node13;
        node12.Left = node14;
        node12.Right = node15;

        var root2 = new Node(2);
        var node24 = new Node(4);
        var node25 = new Node(5);
        root2.Left = node24;
        root2.Right = node25;

        var result = CheckSubtree.ContainsSubtree(root1, root2);
        
        result.Should().BeTrue();
    }

    [Test]
    public void ContainsSubtree_When_small_tree_is_subtree_but_big_tree_has_duplicates_Should_return_true()
    {
        var root1 = new Node(1);
        var node12 = new Node(2);
        var node13 = new Node(3);
        var node14 = new Node(4);
        var node15 = new Node(5);
        var node12d = new Node(2);
        var node14d = new Node(4);

        root1.Left = node12;
        root1.Right = node13;
        node12.Left = node14;
        node12.Right = node15;
        node13.Right = node12d;
        node12d.Left = node14d;

        var root2 = new Node(2);
        var node24 = new Node(4);
        var node25 = new Node(5);
        root2.Left = node24;
        root2.Right = node25;

        var result = CheckSubtree.ContainsSubtree(root1, root2);
        
        result.Should().BeTrue();
    }
}
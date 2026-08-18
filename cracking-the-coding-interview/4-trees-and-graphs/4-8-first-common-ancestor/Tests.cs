using FluentAssertions;
using NUnit.Framework;

namespace FirstCommonAncestor;

[TestFixture]
public class Tests
{
    [Test]
    public void Find_When_root_is_null_Should_throw_ArgumentNullException()
    {
        Action act = () => FirstCommonAncestor.Find(null!, new Node<int> { Value = 1 }, new Node<int> { Value = 2 });
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Find_When_firstChild_is_null_Should_throw_ArgumentNullException()
    {
        Action act = () => FirstCommonAncestor.Find(new Node<int> { Value = 0 }, null!, new Node<int> { Value = 2 });
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Find_When_secondChild_is_null_Should_throw_ArgumentNullException()
    {
        Action act = () => FirstCommonAncestor.Find(new Node<int> { Value = 0 }, new Node<int> { Value = 1 }, null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Find_When_complex_tree_Should_return_expected_node()
    {
        var node1 = new Node<int> { Value = 1 };
        var node2 = new Node<int> { Value = 2 };
        var node3 = new Node<int> { Value = 3 };
        var node4 = new Node<int> { Value = 4 };
        var node5 = new Node<int> { Value = 5 };
        var node6 = new Node<int> { Value = 6 };
        var node7 = new Node<int> { Value = 7 };

        node1.Right = node2;
        node2.Left = node3;
        node2.Right = node4;
        node4.Left = node5;
        node4.Right = node6;
        node6.Left = node7;

        var result = FirstCommonAncestor.Find(node1, node3, node6);

        result.Should().Be(node2);
    }

    [Test]
    public void Find_When_simple_tree_Should_return_expected_node()
    {
        var node1 = new Node<int> { Value = 1 };
        var node2 = new Node<int> { Value = 2 };
        var node3 = new Node<int> { Value = 3 };

        node1.Left = node2;
        node1.Right = node3;

        var result = FirstCommonAncestor.Find(node1, node2, node3);

        result.Should().Be(node1);
    }

    [Test]
    public void Find_When_medium_tree_Should_return_expected_node()
    {
        var node1 = new Node<int> { Value = 1 };
        var node2 = new Node<int> { Value = 2 };
        var node3 = new Node<int> { Value = 3 };
        var node4 = new Node<int> { Value = 4 };

        node1.Right = node2;
        node2.Left = node3;
        node2.Right = node4;

        var result = FirstCommonAncestor.Find(node1, node3, node4);

        result.Should().Be(node2);
    }

    [Test]
    public void Find_When_children_on_one_side_Should_return_expected_node()
    {
        var node1 = new Node<int> { Value = 1 };
        var node2 = new Node<int> { Value = 2 };
        var node3 = new Node<int> { Value = 3 };
        var node4 = new Node<int> { Value = 4 };

        node1.Left = node2;
        node1.Right = node3;
        node3.Left = node4;

        var result = FirstCommonAncestor.Find(node1, node3, node4);

        result.Should().Be(node3);
    }

    [Test]
    public void Find_When_one_child_is_not_in_tree_Should_return_null()
    {
        var node1 = new Node<int> { Value = 1 };
        var node2 = new Node<int> { Value = 2 };
        var node3 = new Node<int> { Value = 3 };
        var node4 = new Node<int> { Value = 4 };

        node1.Left = node2;
        node1.Right = node3;

        var result = FirstCommonAncestor.Find(node1, node4, node2);

        result.Should().BeNull();
    }

    [Test]
    public void Find_When_both_children_are_same_Should_return_expected_node()
    {
        var node1 = new Node<int> { Value = 1 };
        var node2 = new Node<int> { Value = 2 };
        var node3 = new Node<int> { Value = 3 };

        node1.Left = node2;
        node1.Right = node3;

        var result = FirstCommonAncestor.Find(node1, node2, node2);

        result.Should().Be(node2);
    }
}
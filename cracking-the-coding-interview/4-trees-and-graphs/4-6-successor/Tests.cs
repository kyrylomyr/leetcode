using FluentAssertions;
using NUnit.Framework;

namespace Successor;

[TestFixture]
public class Tests
{
    [Test]
    public void FindSuccessor_When_currentNode_is_null_Should_throw_ArgumentNullException()
    {
        var act = () => Successor.FindSuccessor<int>(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void FindSuccessor_When_tree_has_single_node_Should_return_null()
    {
        var root = new Node<int> { Value = 1 };

        var result = Successor.FindSuccessor(root);

        result.Should().BeNull();
    }

    [Test]
    public void FindSuccessor_When_current_node_has_right_subtree_Should_return_left_most_child_of_right_subtree()
    {
        var node1 = new Node<int> { Value = 1 };
        var node2 = new Node<int> { Value = 2 };
        var node3 = new Node<int> { Value = 3 };
        var node4 = new Node<int> { Value = 4 };

        node1.Left = node2;
        node1.Right = node3;
        node3.Left = node4;

        node2.Parent = node1;
        node3.Parent = node1;
        node4.Parent = node3;

        var result = Successor.FindSuccessor(node1);

        result.Should().Be(node4);
    }

    [Test]
    public void FindSuccessor_When_current_node_is_last_right_one_Should_return_null()
    {
        var node1 = new Node<int> { Value = 1 };
        var node2 = new Node<int> { Value = 2 };
        var node3 = new Node<int> { Value = 3 };

        node1.Left = node2;
        node1.Right = node3;

        node2.Parent = node1;
        node3.Parent = node1;

        var result = Successor.FindSuccessor(node3);

        result.Should().BeNull();
    }

    [Test]
    public void FindSuccessor_When_next_node_exists_on_top_of_current_one_Should_return_expected_node()
    {
        var node1 = new Node<int> { Value = 1 };
        var node2 = new Node<int> { Value = 2 };
        var node3 = new Node<int> { Value = 3 };
        var node4 = new Node<int> { Value = 4 };
        var node5 = new Node<int> { Value = 5 };
        var node6 = new Node<int> { Value = 6 };
        var node7 = new Node<int> { Value = 7 };

        node1.Left = node2;
        node1.Right = node3;
        node2.Left = node4;
        node2.Right = node5;
        node4.Left = node6;
        node4.Right = node7;

        node2.Parent = node1;
        node3.Parent = node1;
        node4.Parent = node2;
        node5.Parent = node2;
        node6.Parent = node4;
        node7.Parent = node4;

        var result = Successor.FindSuccessor(node7);

        result.Should().Be(node2);
    }
}
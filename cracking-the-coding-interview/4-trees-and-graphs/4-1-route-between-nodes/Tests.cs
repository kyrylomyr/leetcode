using FluentAssertions;
using NUnit.Framework;

namespace RouteBetweenNodes;

[TestFixture]
public class Tests
{
    [Test]
    public void HasRoute_When_toRoute_is_null_Should_throw_ArgumentNullException()
    {
        var fromNode = new Node<int>();

        var act = () => RouteBetweenNodes.HasRoute(fromNode, null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void HasRoute_When_fromNode_is_null_Should_throw_ArgumentNullException()
    {
        var toNode = new Node<int>();

        var act = () => RouteBetweenNodes.HasRoute(null!, toNode);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void HasRoute_When_two_not_connected_nodes_Should_return_false()
    {
        var fromNode = new Node<int>();
        var toNode = new Node<int>();

        var result = RouteBetweenNodes.HasRoute(fromNode, toNode);

        result.Should().BeFalse();
    }

    [Test]
    public void HasRoute_When_two_connected_nodes_Should_return_true()
    {
        var fromNode = new Node<int>();
        var toNode = new Node<int>();

        fromNode.Children.Add(toNode);

        var result = RouteBetweenNodes.HasRoute(fromNode, toNode);

        result.Should().BeTrue();
    }

    [Test]
    public void HasRoute_When_graph_with_loop_and_nodes_are_connected_Should_return_true()
    {
        var fromNode = new Node<int>();
        var toNode = new Node<int>();
        var node1 = new Node<int>();
        var node2 = new Node<int>();
        var node3 = new Node<int>();

        fromNode.Children.Add(node1);
        fromNode.Children.Add(node2);
        node1.Children.Add(node3);
        node2.Children.Add(node3);
        node3.Children.Add(fromNode);
        node3.Children.Add(toNode);
        toNode.Children.Add(node2);

        var result = RouteBetweenNodes.HasRoute(fromNode, toNode);

        result.Should().BeTrue();
    }

    [Test]
    public void HasRoute_When_graph_with_loop_and_nodes_are_not_connected_Should_return_false()
    {
        var fromNode = new Node<int>();
        var toNode = new Node<int>();
        var node1 = new Node<int>();
        var node2 = new Node<int>();
        var node3 = new Node<int>();

        fromNode.Children.Add(node1);
        fromNode.Children.Add(node2);
        node1.Children.Add(node3);
        node2.Children.Add(node3);
        node3.Children.Add(fromNode);
        toNode.Children.Add(node2);
        toNode.Children.Add(node3);

        var result = RouteBetweenNodes.HasRoute(fromNode, toNode);

        result.Should().BeFalse();
    }
}
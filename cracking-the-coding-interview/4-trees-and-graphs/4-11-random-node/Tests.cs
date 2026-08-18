using FluentAssertions;
using NUnit.Framework;

namespace RandomNode;

[TestFixture]
public class Tests
{
    [Test]
    public void Constructor_When_value_is_null_Should_throw_ArgumentNullException()
    {
        Action act = () => new Node<string>(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Constructor_When_value_has_primitive_type_Should_build_and_not_throw_exception()
    {
        Action act = () => new Node<int>(1);
        act.Should().NotThrow();
    }

    [Test]
    public void Insert_When_value_is_null_Should_throw_ArgumentNullException()
    {
        var node = new Node<string>("a");

        Action act = () => node.Insert(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Insert_When_multiple_values_Should_build_expected_tree()
    {
        var root = new Node<int>(5);

        root.Insert(7);
        root.Insert(3);
        root.Insert(4);
        root.Insert(6);
        root.Insert(8);
        root.Insert(2);

        root.Size.Should().Be(7);

        var node3 = root.Left;
        node3.Should().NotBeNull();
        node3!.Size.Should().Be(3);
        node3!.Value.Should().Be(3);

        var node2 = node3.Left;
        node2.Should().NotBeNull();
        node2!.Size.Should().Be(1);
        node2!.Value.Should().Be(2);
        node2!.Left.Should().BeNull();
        node2!.Right.Should().BeNull();

        var node4 = node3.Right;
        node4.Should().NotBeNull();
        node4!.Size.Should().Be(1);
        node4!.Value.Should().Be(4);
        node4!.Left.Should().BeNull();
        node4!.Right.Should().BeNull();

        var node7 = root.Right;
        node7.Should().NotBeNull();
        node7!.Size.Should().Be(3);
        node7!.Value.Should().Be(7);

        var node6 = node7.Left;
        node6.Should().NotBeNull();
        node6!.Size.Should().Be(1);
        node6!.Value.Should().Be(6);
        node6!.Left.Should().BeNull();
        node6!.Right.Should().BeNull();

        var node8 = node7.Right;
        node8.Should().NotBeNull();
        node8!.Size.Should().Be(1);
        node8!.Value.Should().Be(8);
        node8!.Left.Should().BeNull();
        node8!.Right.Should().BeNull();
    }

    [Test]
    public void Find_When_value_is_null_Should_throw_ArgumentNullException()
    {
        var node = new Node<string>("a");

        Action act = () => node.Find(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Find_When_value_doesnt_exist_Should_return_null()
    {
        var root = new Node<int>(5);
        root.Insert(7);
        root.Insert(3);
        root.Insert(4);

        var node = root.Find(9);

        node.Should().BeNull();
    }

    [Test]
    public void Find_When_value_exists_Should_return_node()
    {
        var root = new Node<int>(5);
        root.Insert(7);
        root.Insert(3);
        root.Insert(4);

        var node = root.Find(4);

        node.Should().NotBeNull();
        node!.Value.Should().Be(4);
    }

    [Test]
    public void Delete_When_value_is_null_Should_throw_ArgumentNullException()
    {
        var node = new Node<string>("a");

        Action act = () => node.Delete(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Delete_When_node_is_the_leaf_Should_delete_as_expected()
    {
        var root = new Node<int>(5);
        root.Insert(7);
        root.Insert(3);
        root.Insert(4);
        root.Insert(6);
        root.Insert(8);
        root.Insert(2);

        root.Delete(2);

        root.Size.Should().Be(6);

        var node3 = root.Left;
        node3.Should().NotBeNull();
        node3!.Size.Should().Be(2);
        node3!.Value.Should().Be(3);
        node3!.Left.Should().BeNull();

        var node4 = node3.Right;
        node4.Should().NotBeNull();
        node4!.Size.Should().Be(1);
        node4!.Value.Should().Be(4);
        node4!.Left.Should().BeNull();
        node4!.Right.Should().BeNull();

        var node7 = root.Right;
        node7.Should().NotBeNull();
        node7!.Size.Should().Be(3);
        node7!.Value.Should().Be(7);

        var node6 = node7.Left;
        node6.Should().NotBeNull();
        node6!.Size.Should().Be(1);
        node6!.Value.Should().Be(6);
        node6!.Left.Should().BeNull();
        node6!.Right.Should().BeNull();

        var node8 = node7.Right;
        node8.Should().NotBeNull();
        node8!.Size.Should().Be(1);
        node8!.Value.Should().Be(8);
        node8!.Left.Should().BeNull();
        node8!.Right.Should().BeNull();
    }

    [Test]
    public void Delete_When_node_has_only_one_child_Should_delete_as_expected()
    {
        var root = new Node<int>(5);
        root.Insert(7);
        root.Insert(3);
        root.Insert(4);
        root.Insert(6);
        root.Insert(8);

        root.Delete(3);

        root.Size.Should().Be(5);

        var node4 = root.Left;
        node4.Should().NotBeNull();
        node4!.Size.Should().Be(1);
        node4!.Value.Should().Be(4);
        node4!.Left.Should().BeNull();
        node4!.Right.Should().BeNull();

        var node7 = root.Right;
        node7.Should().NotBeNull();
        node7!.Size.Should().Be(3);
        node7!.Value.Should().Be(7);

        var node6 = node7.Left;
        node6.Should().NotBeNull();
        node6!.Size.Should().Be(1);
        node6!.Value.Should().Be(6);
        node6!.Left.Should().BeNull();
        node6!.Right.Should().BeNull();

        var node8 = node7.Right;
        node8.Should().NotBeNull();
        node8!.Size.Should().Be(1);
        node8!.Value.Should().Be(8);
        node8!.Left.Should().BeNull();
        node8!.Right.Should().BeNull();
    }

    [Test]
    public void Delete_When_node_has_two_children_Should_delete_as_expected()
    {
        var root = new Node<int>(5);
        root.Insert(7);
        root.Insert(4);
        root.Insert(6);
        root.Insert(8);

        root.Delete(7);

        root.Size.Should().Be(4);

        var node4 = root.Left;
        node4.Should().NotBeNull();
        node4!.Size.Should().Be(1);
        node4!.Value.Should().Be(4);
        node4!.Left.Should().BeNull();
        node4!.Right.Should().BeNull();

        var node8 = root.Right;
        node8.Should().NotBeNull();
        node8!.Size.Should().Be(2);
        node8!.Value.Should().Be(8);

        var node6 = node8.Left;
        node6.Should().NotBeNull();
        node6!.Size.Should().Be(1);
        node6!.Value.Should().Be(6);
        node6!.Left.Should().BeNull();
        node6!.Right.Should().BeNull();
    }

    [Test]
    public void Delete_When_node_is_root_Should_delete_as_expected()
    {
        var root = new Node<int>(5);
        root.Insert(7);
        root.Insert(4);
        root.Insert(6);
        root.Insert(8);

        root = root.Delete(5);

        root.Should().NotBeNull();
        root!.Size.Should().Be(4);
        root!.Value.Should().Be(6);

        var node4 = root.Left;
        node4.Should().NotBeNull();
        node4!.Size.Should().Be(1);
        node4!.Value.Should().Be(4);
        node4!.Left.Should().BeNull();
        node4!.Right.Should().BeNull();

        var node7 = root.Right;
        node7.Should().NotBeNull();
        node7!.Size.Should().Be(2);
        node7!.Value.Should().Be(7);

        var node8 = node7.Right;
        node8.Should().NotBeNull();
        node8!.Size.Should().Be(1);
        node8!.Value.Should().Be(8);
        node8!.Left.Should().BeNull();
        node8!.Right.Should().BeNull();
    }

    [Test]
    public void GetRandomNode_When_tree_has_single_node_Should_return_it()
    {
        var root = new Node<int>(5);

        var node = root.GetRandomNode();

        node.Should().NotBeNull();
        node.Value.Should().Be(5);
    }

    [Test]
    public void GetNodeByIndex_When_tree_has_single_node_Should_return_it()
    {
        var root = new Node<int>(5);

        var node = root.GetNodeByIndex(0);

        node.Should().NotBeNull();
        node.Value.Should().Be(5);
    }

    [Test]
    public void GetNodeByIndex_When_all_possibles_indexes_Should_return_every_node()
    {
        var root = new Node<int>(5);
        root.Insert(7);
        root.Insert(3);
        root.Insert(4);
        root.Insert(6);
        root.Insert(8);
        root.Insert(2);

        var nodes = new List<Node<int>>();
        for (var i = 0; i < root.Size; i++)
        {
            nodes.Add(root.GetNodeByIndex(i));
        }

        nodes.Should().HaveCount(root.Size);
        nodes.Where(n => n != null).Select(n => n.Value)
             .Should().BeEquivalentTo(new[] { 2, 3, 4, 5, 6, 7, 8 });
    }
}
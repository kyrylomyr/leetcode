using FluentAssertions;
using NUnit.Framework;

namespace ListOfDepths;

[TestFixture]
public class Tests
{
    [Test]
    public void Build_When_root_is_null_Should_throw_ArgumentNullException()
    {
        var act = () => ListOfDepths.Build<int>(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Build_When_single_node_Should_return_list_with_single_node()
    {
        var root = new Node<int> { Value = 1 };

        var result = ListOfDepths.Build(root);

        result.Should().HaveCount(1);
        result[0].Should().HaveCount(1);
        result[0].First().Value.Should().Be(1);
    }

    [Test]
    public void Build_When_tree_with_multiple_nodes_Should_return_expected_lists()
    {
        var root = new Node<int>
        {
            Value = 1,
            Left = new Node<int>
            {
                Value = 2,
                Left = new Node<int>
                {
                    Value = 3
                },
                Right = new Node<int>
                {
                    Value = 4
                }
            },
            Right = new Node<int>
            {
                Value = 5,
                Left = new Node<int>
                {
                    Value = 6
                },
                Right = new Node<int>
                {
                    Value = 7
                }
            }
        };

        var result = ListOfDepths.Build(root);

        result.Should().BeEquivalentTo(
            new[]
            {
                new[] { root },
                new[] { root.Left, root.Right },
                new[] { root.Left.Left, root.Left.Right, root.Right.Left, root.Right.Right }
            });
    }
}
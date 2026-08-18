using FluentAssertions;
using NUnit.Framework;

namespace CheckBalanced;

[TestFixture]
public class Tests
{
    [Test]
    public void CheckTree_When_root_is_null_Should_throw_ArgumentNullException()
    {
        var act = () => CheckBalanced.CheckTree<int>(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void CheckTree_When_tree_with_single_node_Should_return_true()
    {
        var root = new Node<int> { Value = 1 };

        var result = CheckBalanced.CheckTree(root);

        result.Should().BeTrue();
    }

    [Test]
    public void CheckTree_When_tree_is_balanced_Should_return_true()
    {
        var root = new Node<int>
        {
            Value = 1,
            Left = new Node<int>
            {
                Value = 2,
                Left = new Node<int> { Value = 3 },
                Right = new Node<int> { Value = 4 }
            },
            Right = new Node<int>
            {
                Value = 5,
                Left = new Node<int> { Value = 6 }
            }
        };

        var result = CheckBalanced.CheckTree(root);

        result.Should().BeTrue();
    }

    [Test]
    public void CheckTree_When_tree_is_unbalanced_Should_return_false()
    {
        var root = new Node<int>
        {
            Value = 1,
            Left = new Node<int>
            {
                Value = 2,
                Left = new Node<int> { Value = 3 },
                Right = new Node<int> { Value = 4 }
            },
            Right = new Node<int>
            {
                Value = 5,
                Left = new Node<int>
                {
                    Value = 6,
                    Left = new Node<int>
                    {
                        Value = 8,
                        Left = new Node<int> { Value = 0 }
                    },
                    Right = new Node<int> { Value = 9 }
                },
                Right = new Node<int> { Value = 7 }
            }
        };

        var result = CheckBalanced.CheckTree(root);

        result.Should().BeFalse();
    }
}
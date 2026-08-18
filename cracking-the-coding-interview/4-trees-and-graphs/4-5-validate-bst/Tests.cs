using FluentAssertions;
using NUnit.Framework;

namespace ValidateBst;

[TestFixture]
public class Tests
{
    [Test]
    public void Validate_When_root_is_null_Should_throw_ArgumentNullException()
    {
        var act = () => ValidateBst.Validate(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Validate_When_tree_has_single_node_Should_return_true()
    {
        var root = new Node { Value = 1 };

        var result = ValidateBst.Validate(root);

        result.Should().BeTrue();
    }

    [Test]
    public void Validate_When_valid_bst_with_duplicates_Should_return_true()
    {
        var root = new Node
        {
            Value = 20,
            Left = new Node { Value = 20 }
        };

        var result = ValidateBst.Validate(root);

        result.Should().BeTrue();
    }

    [Test]
    public void Validate_When_invalid_bst_with_duplicates_Should_return_false()
    {
        var root = new Node
        {
            Value = 20,
            Right = new Node { Value = 20 }
        };

        var result = ValidateBst.Validate(root);

        result.Should().BeFalse();
    }

    [Test]
    public void Validate_When_invalid_bst_Should_return_false()
    {
        var root = new Node
        {
            Value = 20,
            Left = new Node
            {
                Value = 10,
                Right = new Node { Value = 25 }
            },
            Right = new Node { Value = 30 }
        };

        var result = ValidateBst.Validate(root);

        result.Should().BeFalse();
    }

    [Test]
    public void Validate_When_valid_bst_Should_return_true()
    {
        var root = new Node
        {
            Value = 20,
            Left = new Node
            {
                Value = 10,
                Left = new Node
                {
                    Value = 5,
                    Left = new Node { Value = 3 },
                    Right = new Node { Value = 7 }
                },
                Right = new Node
                {
                    Value = 15,
                    Right = new Node { Value = 17 }
                }
            },
            Right = new Node { Value = 30 }
        };

        var result = ValidateBst.Validate(root);

        result.Should().BeTrue();
    }
}
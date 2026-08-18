using FluentAssertions;
using NUnit.Framework;

namespace PathsWithSum;

[TestFixture]
public class Tests
{
    [Test]
    public void Count_When_root_is_null_Should_throw_ArgumentNullException()
    {
        Action act = () => PathsWithSum.Count(null!, 0);
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    [TestCase(9, 0)]
    [TestCase(8, 3)]
    [TestCase(0, 0)]
    [TestCase(-3, 1)]
    public void Count_When_valid_tree_Should_return_expected_count(int targetSum, int expectedCount)
    {
        var root = new Node(10)
        {
            Left = new Node(5)
            {
                Left = new Node(3)
                {
                    Left = new Node(3),
                    Right = new Node(-2)
                },
                Right = new Node(1)
                {
                    Right = new Node(2)
                }
            },
            Right = new Node(-3)
            {
                Right = new Node(11)
            }
        };

        var result = PathsWithSum.Count(root, targetSum);

        result.Should().Be(expectedCount);
    }
}
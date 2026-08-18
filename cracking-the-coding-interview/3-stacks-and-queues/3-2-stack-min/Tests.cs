using FluentAssertions;
using NUnit.Framework;

namespace StackMin;

[TestFixture]
public class Tests
{
    [Test]
    public void Min_When_first_item_is_min_Should_return_min_correctly()
    {
        var stack = new StackMin();

        stack.Push(1);
        stack.Push(3);
        stack.Push(5);

        stack.Min().Should().Be(1);
    }

    [Test]
    public void Min_When_min_item_in_the_middle_Should_return_min_correctly()
    {
        var stack = new StackMin();

        stack.Push(5);
        stack.Push(1);
        stack.Push(3);

        stack.Min().Should().Be(1);
    }

    [Test]
    public void Min_When_stack_is_empty_Should_throw_exception()
    {
        var stack = new StackMin();

        var act = () => stack.Min();

        act.Should().Throw<InvalidOperationException>();
    }

    [Test]
    public void Pop_When_all_items_equal_Should_not_throw_exception()
    {
        var stack = new StackMin();

        stack.Push(1);
        stack.Push(1);
        stack.Push(1);

        stack.Pop();
        stack.Pop();
        stack.Pop();
    }
}
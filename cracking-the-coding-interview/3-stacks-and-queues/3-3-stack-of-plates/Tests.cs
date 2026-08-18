using FluentAssertions;
using NUnit.Framework;

namespace StackOfPlates;

[TestFixture]
public class Tests
{
    [Test]
    public void Constructor_When_maxStackCapacity_is_less_than_1_Should_throw_ArgumentException()
    {
        var act = () => new StackOfPlates<int>(0);

        act.Should().Throw<ArgumentException>();
    }

    [Test]
    public void IsEmpty_When_stacks_is_empty_Should_return_true()
    {
        var stack = new StackOfPlates<int>(1);

        stack.IsEmpty().Should().BeTrue();
    }

    [Test]
    public void IsEmpty_When_stacks_is_not_empty_Should_return_false()
    {
        var stack = new StackOfPlates<int>(1);
        stack.Push(1);

        stack.IsEmpty().Should().BeFalse();
    }

    [Test]
    public void GetStacksCount_When_stacks_is_empty_Should_return_0()
    {
        var stack = new StackOfPlates<int>(1);

        stack.GetStacksCount().Should().Be(0);
    }

    [Test]
    public void GetStacksCount_When_stacks_is_not_empty_Should_return_stacks_count()
    {
        var stack = new StackOfPlates<int>(2);
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        stack.Push(4);
        stack.Push(5);

        stack.GetStacksCount().Should().Be(3);
    }

    [Test]
    public void When_items_pushed_to_stack_Should_same_items_be_popped()
    {
        var stack = new StackOfPlates<int>(2);
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        stack.Push(4);
        stack.Push(5);

        stack.Pop().Should().Be(5);
        stack.Pop().Should().Be(4);
        stack.Pop().Should().Be(3);
        stack.Pop().Should().Be(2);
        stack.Pop().Should().Be(1);
    }

    [Test]
    public void Pop_When_items_popped_Should_remove_empty_stacks()
    {
        var stack = new StackOfPlates<int>(2);
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        stack.Push(4);
        stack.Push(5);

        stack.Pop();
        stack.Pop();
        stack.Pop();

        stack.GetStacksCount().Should().Be(1);
    }

    [Test]
    public void PopAt_When_middle_stack_Should_return_correct_items()
    {
        var stack = new StackOfPlates<int>(2);
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);
        stack.Push(4);
        stack.Push(5);

        stack.PopAt(1).Should().Be(4);
        stack.PopAt(1).Should().Be(3);
        stack.PopAt(1).Should().Be(5);
    }

    [Test]
    public void PopAt_When_invalid_stack_Should_throw_exception()
    {
        var stack = new StackOfPlates<int>(2);
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        var act = () => stack.PopAt(3);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
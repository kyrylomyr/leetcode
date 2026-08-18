using FluentAssertions;
using NUnit.Framework;

namespace ThreeInOne;

[TestFixture]
public class Tests
{
    [Test]
    public void Constructor_When_singleStackSize_is_zero_Should_throw_ArgumentException()
    {
        var act = () => new ArrayMultiStack<int>(0, 1);

        act.Should().Throw<ArgumentException>();
    }

    [Test]
    public void Constructor_When_numberOfStacks_is_zero_Should_throw_ArgumentException()
    {
        var act = () => new ArrayMultiStack<int>(1, 0);

        act.Should().Throw<ArgumentException>();
    }

    [Test]
    public void Push_When_invalid_stack_Should_throw_ArgumentException()
    {
        var stack = new ArrayMultiStack<int>(2, 3);

        var act = () => stack.Push(1, -1);

        act.Should().Throw<IndexOutOfRangeException>();
    }

    [Test]
    public void Pop_When_invalid_stack_Should_throw_ArgumentException()
    {
        var stack = new ArrayMultiStack<int>(2, 3);

        var act = () => stack.Pop(-1);

        act.Should().Throw<IndexOutOfRangeException>();
    }

    [Test]
    public void Peek_When_invalid_stack_Should_throw_ArgumentException()
    {
        var stack = new ArrayMultiStack<int>(2, 3);

        var act = () => stack.Peek(-1);

        act.Should().Throw<IndexOutOfRangeException>();
    }

    [Test]
    public void IsEmpty_When_invalid_stack_Should_throw_ArgumentException()
    {
        var stack = new ArrayMultiStack<int>(2, 3);

        var act = () => stack.IsEmpty(-1);

        act.Should().Throw<IndexOutOfRangeException>();
    }

    [Test]
    public void When_push_item_Should_pop_returns_the_same_item()
    {
        var stack = new ArrayMultiStack<int>(2, 3);

        stack.Push(1, 1);

        stack.Pop(1).Should().Be(1);
    }

    [Test]
    public void When_push_more_items_than_initial_size_Should_grow_the_internal_array()
    {
        var stack = new ArrayMultiStack<int>(2, 3);

        stack.Push(1, 1);
        stack.Push(2, 1);
        stack.Push(3, 1);
        stack.Push(4, 1);
        stack.Push(5, 1);

        stack.Pop(1).Should().Be(5);
        stack.Pop(1).Should().Be(4);
        stack.Pop(1).Should().Be(3);
        stack.Pop(1).Should().Be(2);
        stack.Pop(1).Should().Be(1);
    }

    [Test]
    public void When_multiple_stacks_used_Should_not_corrupt_each_other()
    {
        var stack = new ArrayMultiStack<int>(2, 3);

        stack.Push(6, 2);
        stack.Push(7, 2);
        stack.Push(8, 2);
        stack.Push(9, 2);
        stack.Push(10, 2);

        stack.Push(1, 1);
        stack.Push(2, 1);
        stack.Push(3, 1);
        stack.Push(4, 1);
        stack.Push(5, 1);

        stack.Pop(1).Should().Be(5);
        stack.Pop(1).Should().Be(4);
        stack.Pop(1).Should().Be(3);
        stack.Pop(1).Should().Be(2);
        stack.Pop(1).Should().Be(1);

        stack.Pop(2).Should().Be(10);
        stack.Pop(2).Should().Be(9);
        stack.Pop(2).Should().Be(8);
        stack.Pop(2).Should().Be(7);
        stack.Pop(2).Should().Be(6);
    }

    [Test]
    public void IsEmpty_When_new_stack_Should_return_true()
    {
        var stack = new ArrayMultiStack<int>(2, 3);

        stack.IsEmpty(1).Should().BeTrue();
    }

    [Test]
    public void IsEmpty_When_last_item_was_popped_Should_return_true()
    {
        var stack = new ArrayMultiStack<int>(2, 3);

        stack.Push(1, 1);
        stack.Pop(1).Should().Be(1);

        stack.IsEmpty(1).Should().BeTrue();
    }

    [Test]
    public void Peek_When_item_was_picked_Should_pop_return_the_same_item()
    {
        var stack = new ArrayMultiStack<int>(2, 3);

        stack.Push(1, 1);
        stack.Peek(1).Should().Be(1);
        stack.Pop(1).Should().Be(1);
    }
}
using FluentAssertions;
using NUnit.Framework;

namespace SortStack;

[TestFixture]
public class Tests
{
    [Test]
    public void Sort_When_empty_stack_Should_return_empty_stack()
    {
        var stack = new Stack<int>();

        SortStack.Sort(stack);
        
        stack.Should().BeEmpty();
    }

    [Test]
    public void Sort_When_unsorted_items_Should_sort_them()
    {
        var stack = new Stack<int>();
        stack.Push(2);
        stack.Push(3);
        stack.Push(1);
        stack.Push(5);
        stack.Push(8);

        SortStack.Sort(stack);

        stack.Should().BeInAscendingOrder();
    }
}
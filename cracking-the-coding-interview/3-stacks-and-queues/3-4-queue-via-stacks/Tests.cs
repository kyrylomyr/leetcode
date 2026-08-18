using FluentAssertions;
using NUnit.Framework;

namespace QueueViaStacks;

[TestFixture]
public class Tests
{
    [Test]
    public void Dequeue_When_queue_is_empty_Should_throw_exception()
    {
        var queue = new QueueViaStacks<int>();

        var act = () => queue.Dequeue();

        act.Should().Throw<InvalidOperationException>();
    }

    [Test]
    public void Count_When_empty_queue_Should_return_0()
    {
        var queue = new QueueViaStacks<int>();

        queue.Count().Should().Be(0);
    }

    [Test]
    public void Dequeue_When_queue_has_items_Should_return_expected_items()
    {
        var queue = new QueueViaStacks<int>();

        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);

        queue.Dequeue().Should().Be(1);
        queue.Dequeue().Should().Be(2);
        queue.Dequeue().Should().Be(3);
    }

    [Test]
    public void Dequeue_When_operations_are_interleaved_Should_return_expected_items()
    {
        var queue = new QueueViaStacks<int>();

        queue.Enqueue(1);
        queue.Enqueue(2);

        queue.Dequeue().Should().Be(1);

        queue.Enqueue(3);
        
        queue.Dequeue().Should().Be(2);
        queue.Dequeue().Should().Be(3);
    }
}
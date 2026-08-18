using FluentAssertions;
using NUnit.Framework;

[TestFixture]
public class CircularArrayTests
{
    [Test]
    [TestCase(-5)]
    [TestCase(-1)]
    [TestCase(10)]
    [TestCase(7)]
    public void IndexerGet_When_indexOutOfRange_Should_throwException(int index)
    {
        var array = new CircularArray<int>(7);

        var act = () => array[index];

        act.Should().ThrowExactly<IndexOutOfRangeException>();
    }

    [Test]
    [TestCase(-5)]
    [TestCase(-1)]
    [TestCase(10)]
    [TestCase(7)]
    public void IndexerSet_When_indexOutOfRange_Should_throwException(int index)
    {
        var array = new CircularArray<int>(7);

        var act = () => array[index] = 17;

        act.Should().ThrowExactly<IndexOutOfRangeException>();
    }

    [Test]
    public void ForEachLoop_When_newArray_Should_loopCorrectly()
    {
        var array = new CircularArray<int>(5);
        array[0] = 11;
        array[1] = 13;
        array[2] = 15;
        array[3] = 17;
        array[4] = 19;

        var items = new List<int>();
        foreach (var item in array)
        {
            items.Add(item);
        }

        items.Should().BeEquivalentTo(
            new[] { 11, 13, 15, 17, 19 },
            opt => opt.WithStrictOrdering());
    }

    [Test]
    public void ToList_When_newArray_Should_produceExpectedList()
    {
        var array = new CircularArray<int>(5);
        array[0] = 11;
        array[1] = 13;
        array[2] = 15;
        array[3] = 17;
        array[4] = 19;

        var items = array.ToList();

        items.Should().BeEquivalentTo(
            new[] { 11, 13, 15, 17, 19 },
            opt => opt.WithStrictOrdering());
    }

    [Test]
    public void Rotate_When_rotateRightForLessThanArrayLength_Should_indexesPointToRotatedItems()
    {
        var array = new CircularArray<int>(5);
        array[0] = 11;
        array[1] = 13;
        array[2] = 15;
        array[3] = 17;
        array[4] = 19;

        array.Rotate(3);

        array[0].Should().Be(15);
        array[1].Should().Be(17);
        array[2].Should().Be(19);
        array[3].Should().Be(11);
        array[4].Should().Be(13);
    }

    [Test]
    public void Rotate_When_rotateRightForMoreThanArrayLength_Should_indexesPointToRotatedItems()
    {
        var array = new CircularArray<int>(5);
        array[0] = 11;
        array[1] = 13;
        array[2] = 15;
        array[3] = 17;
        array[4] = 19;

        array.Rotate(8);

        array[0].Should().Be(15);
        array[1].Should().Be(17);
        array[2].Should().Be(19);
        array[3].Should().Be(11);
        array[4].Should().Be(13);
    }

    [Test]
    public void Rotate_When_rotateLeftForLessThanArrayLength_Should_indexesPointToRotatedItems()
    {
        var array = new CircularArray<int>(5);
        array[0] = 11;
        array[1] = 13;
        array[2] = 15;
        array[3] = 17;
        array[4] = 19;

        array.Rotate(-3);

        array[0].Should().Be(17);
        array[1].Should().Be(19);
        array[2].Should().Be(11);
        array[3].Should().Be(13);
        array[4].Should().Be(15);
    }

    [Test]
    public void Rotate_When_rotateLeftForMoreThanArrayLength_Should_indexesPointToRotatedItems()
    {
        var array = new CircularArray<int>(5);
        array[0] = 11;
        array[1] = 13;
        array[2] = 15;
        array[3] = 17;
        array[4] = 19;

        array.Rotate(-8);

        array[0].Should().Be(17);
        array[1].Should().Be(19);
        array[2].Should().Be(11);
        array[3].Should().Be(13);
        array[4].Should().Be(15);
    }

    [Test]
    public void IndexerSet_When_rotateArrayAndSetNewValue_Should_modifyArrayCorrectly()
    {
        var array = new CircularArray<int>(5);
        array[0] = 11;
        array[1] = 13;
        array[2] = 15;
        array[3] = 17;
        array[4] = 19;

        array.Rotate(-8);

        array[2] = 100;

        array[0].Should().Be(17);
        array[1].Should().Be(19);
        array[2].Should().Be(100);
        array[3].Should().Be(13);
        array[4].Should().Be(15);
    }

    [Test]
    public void Rotate_When_rotateForLessThanArrayLength_Should_enumerableShouldReflectRotation()
    {
        var array = new CircularArray<int>(5);
        array[0] = 11;
        array[1] = 13;
        array[2] = 15;
        array[3] = 17;
        array[4] = 19;

        array.Rotate(3);

        var items = array.ToList();

        items.Should().BeEquivalentTo(
            new[] { 15, 17, 19, 11, 13 },
            opt => opt.WithStrictOrdering());
    }

    [Test]
    public void ForEachLoop_When_rotateFirst_Should_loopCorrectly()
    {
        var array = new CircularArray<int>(5);
        array[0] = 11;
        array[1] = 13;
        array[2] = 15;
        array[3] = 17;
        array[4] = 19;

        array.Rotate(3);

        var items = new List<int>();
        foreach (var item in array)
        {
            items.Add(item);
        }

        items.Should().BeEquivalentTo(
            new[] { 15, 17, 19, 11, 13 },
            opt => opt.WithStrictOrdering());
    }

    [Test]
    public void ToList_When_rotateFirst_Should_produceExpectedList()
    {
        var array = new CircularArray<int>(5);
        array[0] = 11;
        array[1] = 13;
        array[2] = 15;
        array[3] = 17;
        array[4] = 19;

        array.Rotate(-3);

        var items = array.ToList();

        items.Should().BeEquivalentTo(
            new[] { 17, 19, 11, 13, 15 },
            opt => opt.WithStrictOrdering());
    }
}
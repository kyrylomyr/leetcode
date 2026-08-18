using FluentAssertions;
using NUnit.Framework;

namespace MinimalTree;

[TestFixture]
public class Tests
{
    [Test]
    public void BuildFromSortedArray_When_array_is_empty_Should_return_null()
    {
        var result = MinimalTree.BuildFromSortedArray(Array.Empty<int>());
        result.Should().BeNull();
    }

    [Test]
    public void BuildFromSortedArray_When_array_is_null_Should_throw_ArgumentNullException()
    {
        var act = () => MinimalTree.BuildFromSortedArray(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void BuildFromSortedArray_When_array_has_one_element_Should_return_that_element()
    {
        var sortedArray = new[] { 1 };

        var result = MinimalTree.BuildFromSortedArray(sortedArray);

        result?.Value.Should().Be(1);
        result?.Left.Should().BeNull();
        result?.Right.Should().BeNull();
    }

    [Test]
    public void BuildFromSortedArray_When_array_has_odd_number_of_elements_Should_return_expected_tree()
    {
        var sortedArray = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        var result = MinimalTree.BuildFromSortedArray(sortedArray);

        result?.Value.Should().Be(5);

        result?.Left?.Value.Should().Be(2);
        result?.Right?.Value.Should().Be(7);

        result?.Left?.Left?.Value.Should().Be(1);
        result?.Left?.Right?.Value.Should().Be(3);

        result?.Right?.Left?.Value.Should().Be(6);
        result?.Right?.Right?.Value.Should().Be(8);

        result?.Left?.Left?.Left.Should().BeNull();
        result?.Left?.Left?.Right.Should().BeNull();

        result?.Left?.Right?.Left.Should().BeNull();
        result?.Left?.Right?.Right?.Value.Should().Be(4);

        result?.Right?.Left?.Left.Should().BeNull();
        result?.Right?.Left?.Right.Should().BeNull();

        result?.Right?.Right?.Left.Should().BeNull();
        result?.Right?.Right?.Right?.Value.Should().Be(9);
    }

    [Test]
    public void BuildFromSortedArray_When_array_has_even_number_of_elements_Should_return_expected_tree()
    {
        var sortedArray = new[] { 1, 2, 3, 4, 5, 6, 7, 8 };

        var result = MinimalTree.BuildFromSortedArray(sortedArray);

        result?.Value.Should().Be(4);

        result?.Left?.Value.Should().Be(2);
        result?.Right?.Value.Should().Be(6);

        result?.Left?.Left?.Value.Should().Be(1);
        result?.Left?.Right?.Value.Should().Be(3);

        result?.Right?.Left?.Value.Should().Be(5);
        result?.Right?.Right?.Value.Should().Be(7);

        result?.Left?.Left?.Left.Should().BeNull();
        result?.Left?.Left?.Right.Should().BeNull();

        result?.Left?.Right?.Left.Should().BeNull();
        result?.Left?.Right?.Right?.Value.Should().Be(4);

        result?.Right?.Left?.Left.Should().BeNull();
        result?.Right?.Left?.Right.Should().BeNull();

        result?.Right?.Right?.Left.Should().BeNull();
        result?.Right?.Right?.Right?.Value.Should().Be(8);
    }
}
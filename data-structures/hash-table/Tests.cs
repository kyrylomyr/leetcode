using FluentAssertions;
using NUnit.Framework;

namespace HashTable;

[TestFixture]
public class Tests
{
    [Test]
    public void When_multipleItemsAdded_Should_correctlyAddAndGetThem()
    {
        var items = new Dictionary<string, string>
            {
                { "hello", "world" },
                { "here", "we" },
                { "test", "that" },
                { "internally", "expansion" },
                { "of", "array" },
                { "happens", "and" },
                { "items", "relocated" },
                { "correctly", "and" },
                { "new", "one" },
                { "is", "added" }
            };

        var hashTable = new HashTable<string, string>();

        foreach (var (key, value) in items)
        {
            hashTable[key] = value;
        }

        foreach (var (key, expectedValue) in items)
        {
            var value = hashTable[key];

            value.Should().Be(expectedValue);
        }
    }
}

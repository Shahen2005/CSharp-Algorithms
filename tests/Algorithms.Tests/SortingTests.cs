using Algorithms.Core.Sorting;

namespace Algorithms.Tests;

public class SortingTests
{
    public static IEnumerable<object[]> Sorters() => new[]
    {
        new object[] { new BubbleSorter() },
        new object[] { new InsertionSorter() },
        new object[] { new MergeSorter() },
        new object[] { new QuickSorter() },
        new object[] { new HeapSorter() },
    };

    [Theory, MemberData(nameof(Sorters))]
    public void Sorts_random_array(ISorter sorter)
    {
        var rnd = new Random(42);
        var data = Enumerable.Range(0, 1000).Select(_ => rnd.Next(-500, 500)).ToArray();
        var expected = data.OrderBy(x => x).ToArray();

        sorter.Sort(data);

        Assert.Equal(expected, data);
    }

    [Theory, MemberData(nameof(Sorters))]
    public void Handles_edge_cases(ISorter sorter)
    {
        var empty = Array.Empty<int>();
        var single = new[] { 7 };
        var sorted = new[] { 1, 2, 3, 4, 5 };
        var reversed = new[] { 5, 4, 3, 2, 1 };
        var duplicates = new[] { 3, 1, 3, 1, 3 };

        sorter.Sort(empty);
        sorter.Sort(single);
        sorter.Sort(sorted);
        sorter.Sort(reversed);
        sorter.Sort(duplicates);

        Assert.Empty(empty);
        Assert.Equal(new[] { 7 }, single);
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, sorted);
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, reversed);
        Assert.Equal(new[] { 1, 1, 3, 3, 3 }, duplicates);
    }

    [Fact]
    public void Merge_sort_is_stable()
    {
        var words = new[] { "bb", "a2", "cc", "a1", "dd", "a3" };

        new MergeSorter().Sort(words, Comparer<string>.Create((x, y) => x[0].CompareTo(y[0])));

        Assert.Equal(new[] { "a2", "a1", "a3", "bb", "cc", "dd" }, words);
    }

    [Theory, MemberData(nameof(Sorters))]
    public void Null_array_is_rejected(ISorter sorter) =>
        Assert.Throws<ArgumentNullException>(() => sorter.Sort<int>(null!));

    [Theory, MemberData(nameof(Sorters))]
    public void Supports_custom_comparer(ISorter sorter)
    {
        var words = new[] { "pear", "fig", "banana", "kiwi" };

        sorter.Sort(words, Comparer<string>.Create((a, b) => a.Length.CompareTo(b.Length)));

        Assert.Equal("fig", words[0]);
        Assert.Equal("banana", words[^1]);
    }
}

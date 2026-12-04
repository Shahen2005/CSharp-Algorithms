namespace Algorithms.Core.Searching;

public static class Search
{
    /// <summary>Linear search. O(n).</summary>
    public static int Linear<T>(IReadOnlyList<T> items, T target)
    {
        var cmp = EqualityComparer<T>.Default;
        for (int i = 0; i < items.Count; i++)
            if (cmp.Equals(items[i], target)) return i;
        return -1;
    }

    /// <summary>Iterative binary search on a sorted list. O(log n). Returns index or -1.</summary>
    public static int Binary<T>(IReadOnlyList<T> sorted, T target) where T : IComparable<T>
    {
        int lo = 0, hi = sorted.Count - 1;
        while (lo <= hi)
        {
            int mid = lo + (hi - lo) / 2;      // avoids int overflow
            int c = sorted[mid].CompareTo(target);
            if (c == 0) return mid;
            if (c < 0) lo = mid + 1;
            else hi = mid - 1;
        }
        return -1;
    }

    /// <summary>Index of the first element &gt;= target (lower bound). O(log n).</summary>
    public static int LowerBound<T>(IReadOnlyList<T> sorted, T target) where T : IComparable<T>
    {
        int lo = 0, hi = sorted.Count;
        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            if (sorted[mid].CompareTo(target) < 0) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}

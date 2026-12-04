namespace Algorithms.Core.Sorting;

/// <summary>Strategy pattern: every algorithm implements the same interface.</summary>
public interface ISorter
{
    string Name { get; }
    string Complexity { get; }
    void Sort<T>(T[] array, IComparer<T>? comparer = null);
}

public abstract class SorterBase : ISorter
{
    public abstract string Name { get; }
    public abstract string Complexity { get; }

    public void Sort<T>(T[] array, IComparer<T>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(array);
        if (array.Length < 2) return;
        SortCore(array, comparer ?? Comparer<T>.Default);
    }

    protected abstract void SortCore<T>(T[] a, IComparer<T> cmp);

    protected static void Swap<T>(T[] a, int i, int j) => (a[i], a[j]) = (a[j], a[i]);
}

public sealed class BubbleSorter : SorterBase
{
    public override string Name => "Bubble sort";
    public override string Complexity => "O(n^2), best O(n)";

    protected override void SortCore<T>(T[] a, IComparer<T> cmp)
    {
        for (int i = 0; i < a.Length - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < a.Length - 1 - i; j++)
            {
                if (cmp.Compare(a[j], a[j + 1]) > 0) { Swap(a, j, j + 1); swapped = true; }
            }
            if (!swapped) return; // already sorted
        }
    }
}

public sealed class InsertionSorter : SorterBase
{
    public override string Name => "Insertion sort";
    public override string Complexity => "O(n^2), best O(n)";

    protected override void SortCore<T>(T[] a, IComparer<T> cmp)
    {
        for (int i = 1; i < a.Length; i++)
        {
            var key = a[i];
            int j = i - 1;
            while (j >= 0 && cmp.Compare(a[j], key) > 0)
            {
                a[j + 1] = a[j];
                j--;
            }
            a[j + 1] = key;
        }
    }
}

public sealed class MergeSorter : SorterBase
{
    public override string Name => "Merge sort";
    public override string Complexity => "O(n log n), stable, O(n) memory";

    protected override void SortCore<T>(T[] a, IComparer<T> cmp)
    {
        var buffer = new T[a.Length];
        Sort(a, buffer, 0, a.Length - 1, cmp);
    }

    private static void Sort<T>(T[] a, T[] buf, int lo, int hi, IComparer<T> cmp)
    {
        if (lo >= hi) return;
        int mid = lo + (hi - lo) / 2;
        Sort(a, buf, lo, mid, cmp);
        Sort(a, buf, mid + 1, hi, cmp);
        Merge(a, buf, lo, mid, hi, cmp);
    }

    private static void Merge<T>(T[] a, T[] buf, int lo, int mid, int hi, IComparer<T> cmp)
    {
        Array.Copy(a, lo, buf, lo, hi - lo + 1);
        int i = lo, j = mid + 1;
        for (int k = lo; k <= hi; k++)
        {
            if (i > mid) a[k] = buf[j++];
            else if (j > hi) a[k] = buf[i++];
            else if (cmp.Compare(buf[j], buf[i]) < 0) a[k] = buf[j++];
            else a[k] = buf[i++];
        }
    }
}

public sealed class QuickSorter : SorterBase
{
    public override string Name => "Quick sort";
    public override string Complexity => "O(n log n) average, O(n^2) worst";

    protected override void SortCore<T>(T[] a, IComparer<T> cmp) => Sort(a, 0, a.Length - 1, cmp);

    private static void Sort<T>(T[] a, int lo, int hi, IComparer<T> cmp)
    {
        while (lo < hi)
        {
            int p = Partition(a, lo, hi, cmp);
            // Recurse into the smaller part to keep stack depth O(log n)
            if (p - lo < hi - p) { Sort(a, lo, p - 1, cmp); lo = p + 1; }
            else { Sort(a, p + 1, hi, cmp); hi = p - 1; }
        }
    }

    private static int Partition<T>(T[] a, int lo, int hi, IComparer<T> cmp)
    {
        int mid = lo + (hi - lo) / 2;
        Swap(a, mid, hi);                 // middle element as pivot avoids worst case on sorted input
        var pivot = a[hi];
        int i = lo;
        for (int j = lo; j < hi; j++)
        {
            if (cmp.Compare(a[j], pivot) < 0) Swap(a, i++, j);
        }
        Swap(a, i, hi);
        return i;
    }
}

public sealed class HeapSorter : SorterBase
{
    public override string Name => "Heap sort";
    public override string Complexity => "O(n log n), in place";

    protected override void SortCore<T>(T[] a, IComparer<T> cmp)
    {
        int n = a.Length;
        for (int i = n / 2 - 1; i >= 0; i--) SiftDown(a, i, n, cmp);
        for (int end = n - 1; end > 0; end--)
        {
            Swap(a, 0, end);
            SiftDown(a, 0, end, cmp);
        }
    }

    private static void SiftDown<T>(T[] a, int i, int n, IComparer<T> cmp)
    {
        while (true)
        {
            int l = 2 * i + 1, r = l + 1, largest = i;
            if (l < n && cmp.Compare(a[l], a[largest]) > 0) largest = l;
            if (r < n && cmp.Compare(a[r], a[largest]) > 0) largest = r;
            if (largest == i) return;
            Swap(a, i, largest);
            i = largest;
        }
    }
}

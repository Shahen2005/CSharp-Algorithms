namespace Algorithms.Core.DataStructures;

/// <summary>Binary min-heap (priority queue). Push/Pop O(log n), Peek O(1).</summary>
public class MinHeap<T>
{
    private readonly List<T> _items = new();
    private readonly IComparer<T> _comparer;

    public MinHeap(IComparer<T>? comparer = null) => _comparer = comparer ?? Comparer<T>.Default;

    public int Count => _items.Count;
    public bool IsEmpty => _items.Count == 0;

    public void Push(T item)
    {
        _items.Add(item);
        SiftUp(_items.Count - 1);
    }

    public T Peek() => IsEmpty ? throw new InvalidOperationException("Heap is empty.") : _items[0];

    public T Pop()
    {
        if (IsEmpty) throw new InvalidOperationException("Heap is empty.");
        var top = _items[0];
        int last = _items.Count - 1;
        _items[0] = _items[last];
        _items.RemoveAt(last);
        if (_items.Count > 0) SiftDown(0);
        return top;
    }

    private void SiftUp(int i)
    {
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (_comparer.Compare(_items[i], _items[parent]) >= 0) break;
            (_items[i], _items[parent]) = (_items[parent], _items[i]);
            i = parent;
        }
    }

    private void SiftDown(int i)
    {
        int n = _items.Count;
        while (true)
        {
            int left = 2 * i + 1, right = left + 1, smallest = i;
            if (left < n && _comparer.Compare(_items[left], _items[smallest]) < 0) smallest = left;
            if (right < n && _comparer.Compare(_items[right], _items[smallest]) < 0) smallest = right;
            if (smallest == i) return;
            (_items[i], _items[smallest]) = (_items[smallest], _items[i]);
            i = smallest;
        }
    }
}

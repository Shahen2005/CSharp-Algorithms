using System.Collections;

namespace Algorithms.Core.DataStructures;

/// <summary>
/// Resizable array (like List&lt;T&gt;). Add is amortized O(1), indexer O(1), Insert/RemoveAt O(n).
/// </summary>
public class DynamicArray<T> : IEnumerable<T>
{
    private const int DefaultCapacity = 4;
    private T[] _items;

    public int Count { get; private set; }
    public int Capacity => _items.Length;

    public DynamicArray(int capacity = DefaultCapacity)
    {
        if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        _items = new T[capacity];
    }

    public T this[int index]
    {
        get { CheckIndex(index); return _items[index]; }
        set { CheckIndex(index); _items[index] = value; }
    }

    public void Add(T item)
    {
        EnsureCapacity();
        _items[Count++] = item;
    }

    public void Insert(int index, T item)
    {
        if (index < 0 || index > Count) throw new ArgumentOutOfRangeException(nameof(index));
        EnsureCapacity();
        Array.Copy(_items, index, _items, index + 1, Count - index);
        _items[index] = item;
        Count++;
    }

    public void RemoveAt(int index)
    {
        CheckIndex(index);
        Array.Copy(_items, index + 1, _items, index, Count - index - 1);
        _items[--Count] = default!;
    }

    public bool Remove(T item)
    {
        int index = IndexOf(item);
        if (index < 0) return false;
        RemoveAt(index);
        return true;
    }

    public int IndexOf(T item)
    {
        var comparer = EqualityComparer<T>.Default;
        for (int i = 0; i < Count; i++)
            if (comparer.Equals(_items[i], item)) return i;
        return -1;
    }

    public bool Contains(T item) => IndexOf(item) >= 0;

    private void EnsureCapacity()
    {
        if (Count == _items.Length)
            Array.Resize(ref _items, _items.Length * 2);
    }

    private void CheckIndex(int index)
    {
        if (index < 0 || index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < Count; i++) yield return _items[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

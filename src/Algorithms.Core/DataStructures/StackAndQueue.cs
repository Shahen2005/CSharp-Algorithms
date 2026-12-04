namespace Algorithms.Core.DataStructures;

/// <summary>Common contract for LIFO/FIFO containers (polymorphism via interface).</summary>
public interface IContainer<T>
{
    int Count { get; }
    bool IsEmpty { get; }
    void Put(T item);
    T Take();
    T Peek();
}

/// <summary>LIFO stack backed by an array. Push/Pop are amortized O(1).</summary>
public class ArrayStack<T> : IContainer<T>
{
    private T[] _items = new T[4];

    public int Count { get; private set; }
    public bool IsEmpty => Count == 0;

    public void Push(T item)
    {
        if (Count == _items.Length) Array.Resize(ref _items, _items.Length * 2);
        _items[Count++] = item;
    }

    public T Pop()
    {
        if (IsEmpty) throw new InvalidOperationException("Stack is empty.");
        var item = _items[--Count];
        _items[Count] = default!;
        return item;
    }

    public T Peek() => IsEmpty ? throw new InvalidOperationException("Stack is empty.") : _items[Count - 1];

    void IContainer<T>.Put(T item) => Push(item);
    T IContainer<T>.Take() => Pop();
}

/// <summary>FIFO queue implemented as a circular buffer. Enqueue/Dequeue are amortized O(1).</summary>
public class CircularQueue<T> : IContainer<T>
{
    private T[] _items = new T[4];
    private int _head;
    private int _tail;

    public int Count { get; private set; }
    public bool IsEmpty => Count == 0;

    public void Enqueue(T item)
    {
        if (Count == _items.Length) Grow();
        _items[_tail] = item;
        _tail = (_tail + 1) % _items.Length;
        Count++;
    }

    public T Dequeue()
    {
        if (IsEmpty) throw new InvalidOperationException("Queue is empty.");
        var item = _items[_head];
        _items[_head] = default!;
        _head = (_head + 1) % _items.Length;
        Count--;
        return item;
    }

    public T Peek() => IsEmpty ? throw new InvalidOperationException("Queue is empty.") : _items[_head];

    private void Grow()
    {
        var bigger = new T[_items.Length * 2];
        for (int i = 0; i < Count; i++)
            bigger[i] = _items[(_head + i) % _items.Length];
        _items = bigger;
        _head = 0;
        _tail = Count;
    }

    void IContainer<T>.Put(T item) => Enqueue(item);
    T IContainer<T>.Take() => Dequeue();
}

using System.Collections;

namespace Algorithms.Core.DataStructures;

/// <summary>Singly linked list with head and tail pointers.</summary>
public class SinglyLinkedList<T> : IEnumerable<T>
{
    private sealed class Node
    {
        public T Value;
        public Node? Next;
        public Node(T value) => Value = value;
    }

    private Node? _head;
    private Node? _tail;

    public int Count { get; private set; }

    /// <summary>O(1)</summary>
    public void AddFirst(T value)
    {
        var node = new Node(value) { Next = _head };
        _head = node;
        _tail ??= node;
        Count++;
    }

    /// <summary>O(1)</summary>
    public void AddLast(T value)
    {
        var node = new Node(value);
        if (_tail is null) _head = _tail = node;
        else { _tail.Next = node; _tail = node; }
        Count++;
    }

    /// <summary>O(1)</summary>
    public T RemoveFirst()
    {
        if (_head is null) throw new InvalidOperationException("List is empty.");
        var value = _head.Value;
        _head = _head.Next;
        if (_head is null) _tail = null;
        Count--;
        return value;
    }

    /// <summary>O(n)</summary>
    public bool Remove(T value)
    {
        var comparer = EqualityComparer<T>.Default;
        Node? prev = null, current = _head;

        while (current is not null)
        {
            if (comparer.Equals(current.Value, value))
            {
                if (prev is null) _head = current.Next;
                else prev.Next = current.Next;

                if (current == _tail) _tail = prev;
                Count--;
                return true;
            }
            prev = current;
            current = current.Next;
        }
        return false;
    }

    /// <summary>Reverses the list in place. O(n) time, O(1) memory.</summary>
    public void Reverse()
    {
        Node? prev = null, current = _head;
        _tail = _head;
        while (current is not null)
        {
            var next = current.Next;
            current.Next = prev;
            prev = current;
            current = next;
        }
        _head = prev;
    }

    public bool Contains(T value) => this.Contains(value, EqualityComparer<T>.Default);

    public T First => _head is null ? throw new InvalidOperationException("List is empty.") : _head.Value;
    public T Last => _tail is null ? throw new InvalidOperationException("List is empty.") : _tail.Value;

    public IEnumerator<T> GetEnumerator()
    {
        for (var n = _head; n is not null; n = n.Next) yield return n.Value;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

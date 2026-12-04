namespace Algorithms.Core.DataStructures;

/// <summary>
/// Binary search tree (no duplicates). Average O(log n) for Insert/Contains/Remove, worst case O(n).
/// </summary>
public class BinarySearchTree<T> where T : IComparable<T>
{
    private sealed class Node
    {
        public T Value;
        public Node? Left, Right;
        public Node(T value) => Value = value;
    }

    private Node? _root;

    public int Count { get; private set; }

    public bool Insert(T value)
    {
        if (_root is null) { _root = new Node(value); Count++; return true; }

        var current = _root;
        while (true)
        {
            int cmp = value.CompareTo(current.Value);
            if (cmp == 0) return false;

            if (cmp < 0)
            {
                if (current.Left is null) { current.Left = new Node(value); break; }
                current = current.Left;
            }
            else
            {
                if (current.Right is null) { current.Right = new Node(value); break; }
                current = current.Right;
            }
        }
        Count++;
        return true;
    }

    public bool Contains(T value)
    {
        var current = _root;
        while (current is not null)
        {
            int cmp = value.CompareTo(current.Value);
            if (cmp == 0) return true;
            current = cmp < 0 ? current.Left : current.Right;
        }
        return false;
    }

    public bool Remove(T value)
    {
        int before = Count;
        _root = Remove(_root, value);
        return Count < before;
    }

    private Node? Remove(Node? node, T value)
    {
        if (node is null) return null;

        int cmp = value.CompareTo(node.Value);
        if (cmp < 0) node.Left = Remove(node.Left, value);
        else if (cmp > 0) node.Right = Remove(node.Right, value);
        else
        {
            if (node.Left is null) { Count--; return node.Right; }
            if (node.Right is null) { Count--; return node.Left; }

            // Two children: replace with in-order successor, then remove it from the right subtree
            var successor = node.Right;
            while (successor.Left is not null) successor = successor.Left;
            node.Value = successor.Value;
            node.Right = Remove(node.Right, successor.Value);
        }
        return node;
    }

    public T Min()
    {
        var n = _root ?? throw new InvalidOperationException("Tree is empty.");
        while (n.Left is not null) n = n.Left;
        return n.Value;
    }

    public T Max()
    {
        var n = _root ?? throw new InvalidOperationException("Tree is empty.");
        while (n.Right is not null) n = n.Right;
        return n.Value;
    }

    public int Height() => Height(_root);
    private static int Height(Node? n) => n is null ? 0 : 1 + Math.Max(Height(n.Left), Height(n.Right));

    /// <summary>In-order traversal returns values in sorted order (iterative, uses an explicit stack).</summary>
    public IEnumerable<T> InOrder()
    {
        var stack = new Stack<Node>();
        var current = _root;
        while (current is not null || stack.Count > 0)
        {
            while (current is not null) { stack.Push(current); current = current.Left; }
            current = stack.Pop();
            yield return current.Value;
            current = current.Right;
        }
    }

    /// <summary>Level-order (breadth-first) traversal.</summary>
    public IEnumerable<T> LevelOrder()
    {
        if (_root is null) yield break;
        var queue = new Queue<Node>();
        queue.Enqueue(_root);
        while (queue.Count > 0)
        {
            var n = queue.Dequeue();
            yield return n.Value;
            if (n.Left is not null) queue.Enqueue(n.Left);
            if (n.Right is not null) queue.Enqueue(n.Right);
        }
    }
}

using Algorithms.Core.DataStructures;

namespace Algorithms.Tests;

public class DynamicArrayTests
{
    [Fact]
    public void Add_grows_capacity_and_keeps_order()
    {
        var list = new DynamicArray<int>(2);
        for (int i = 0; i < 10; i++) list.Add(i);

        Assert.Equal(10, list.Count);
        Assert.True(list.Capacity >= 10);
        Assert.Equal(Enumerable.Range(0, 10), list);
    }

    [Fact]
    public void Insert_and_remove_shift_elements()
    {
        var list = new DynamicArray<string>();
        list.Add("a"); list.Add("c");
        list.Insert(1, "b");
        Assert.Equal(new[] { "a", "b", "c" }, list);

        Assert.True(list.Remove("a"));
        Assert.False(list.Remove("zzz"));
        Assert.Equal(new[] { "b", "c" }, list);
    }

    [Fact]
    public void Indexer_out_of_range_throws()
    {
        var list = new DynamicArray<int>();
        Assert.Throws<ArgumentOutOfRangeException>(() => list[0]);
    }
}

public class SinglyLinkedListTests
{
    [Fact]
    public void Add_remove_and_reverse()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(2);
        list.AddLast(3);
        list.AddFirst(1);
        Assert.Equal(new[] { 1, 2, 3 }, list);

        list.Reverse();
        Assert.Equal(new[] { 3, 2, 1 }, list);
        Assert.Equal(3, list.First);
        Assert.Equal(1, list.Last);

        Assert.True(list.Remove(1));
        Assert.Equal(2, list.Last);
        Assert.Equal(3, list.RemoveFirst());
        Assert.Single(list);
    }

    [Fact]
    public void Removing_the_tail_keeps_AddLast_working()
    {
        var list = new SinglyLinkedList<int>();
        list.AddLast(1);
        list.AddLast(2);

        Assert.True(list.Remove(2));
        list.AddLast(3);

        Assert.Equal(new[] { 1, 3 }, list);
        Assert.Equal(3, list.Last);
    }

    [Fact]
    public void RemoveFirst_on_empty_throws() =>
        Assert.Throws<InvalidOperationException>(() => new SinglyLinkedList<int>().RemoveFirst());
}

public class StackQueueTests
{
    [Fact]
    public void Stack_is_lifo()
    {
        var stack = new ArrayStack<int>();
        for (int i = 1; i <= 10; i++) stack.Push(i);

        Assert.Equal(10, stack.Peek());
        Assert.Equal(10, stack.Pop());
        Assert.Equal(9, stack.Count);
    }

    [Fact]
    public void Queue_is_fifo_after_wraparound_and_growth()
    {
        var queue = new CircularQueue<int>();
        queue.Enqueue(1); queue.Enqueue(2); queue.Enqueue(3);
        Assert.Equal(1, queue.Dequeue());
        for (int i = 4; i <= 10; i++) queue.Enqueue(i);

        var result = new List<int>();
        while (!queue.IsEmpty) result.Add(queue.Dequeue());

        Assert.Equal(Enumerable.Range(2, 9), result);
    }

    [Fact]
    public void Containers_work_through_common_interface()
    {
        IContainer<int>[] containers = { new ArrayStack<int>(), new CircularQueue<int>() };
        foreach (var c in containers) { c.Put(1); c.Put(2); }

        Assert.Equal(2, containers[0].Take()); // stack
        Assert.Equal(1, containers[1].Take()); // queue
    }
}

public class BinarySearchTreeTests
{
    private static BinarySearchTree<int> Build(params int[] values)
    {
        var tree = new BinarySearchTree<int>();
        foreach (var v in values) tree.Insert(v);
        return tree;
    }

    [Fact]
    public void InOrder_returns_sorted_values_without_duplicates()
    {
        var tree = Build(50, 30, 70, 20, 40, 60, 80, 30);

        Assert.Equal(new[] { 20, 30, 40, 50, 60, 70, 80 }, tree.InOrder());
        Assert.Equal(7, tree.Count);
        Assert.Equal(20, tree.Min());
        Assert.Equal(80, tree.Max());
        Assert.Equal(3, tree.Height());
    }

    [Fact]
    public void LevelOrder_visits_level_by_level()
    {
        var tree = Build(50, 30, 70, 20, 40);
        Assert.Equal(new[] { 50, 30, 70, 20, 40 }, tree.LevelOrder());
    }

    [Theory]
    [InlineData(20)]  // leaf
    [InlineData(30)]  // two children
    [InlineData(50)]  // root
    public void Remove_keeps_tree_valid(int value)
    {
        var tree = Build(50, 30, 70, 20, 40, 60, 80);

        Assert.True(tree.Remove(value));
        Assert.False(tree.Contains(value));
        Assert.Equal(6, tree.Count);
        Assert.Equal(tree.InOrder().OrderBy(x => x), tree.InOrder());
    }
}

public class MinHeapTests
{
    [Fact]
    public void Pop_on_empty_throws() =>
        Assert.Throws<InvalidOperationException>(() => new MinHeap<int>().Pop());

    [Fact]
    public void Pops_in_ascending_order()
    {
        var heap = new MinHeap<int>();
        foreach (var x in new[] { 5, 3, 8, 1, 9, 2 }) heap.Push(x);

        var result = new List<int>();
        while (!heap.IsEmpty) result.Add(heap.Pop());

        Assert.Equal(new[] { 1, 2, 3, 5, 8, 9 }, result);
    }

    [Fact]
    public void Custom_comparer_makes_max_heap()
    {
        var heap = new MinHeap<int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));
        heap.Push(1); heap.Push(10); heap.Push(5);
        Assert.Equal(10, heap.Peek());
    }
}

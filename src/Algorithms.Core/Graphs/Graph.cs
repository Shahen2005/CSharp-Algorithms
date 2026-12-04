using Algorithms.Core.DataStructures;

namespace Algorithms.Core.Graphs;

/// <summary>Weighted graph stored as an adjacency list. Vertices are 0..n-1.</summary>
public class Graph
{
    private readonly List<(int To, int Weight)>[] _adj;

    public int VertexCount => _adj.Length;
    public bool IsDirected { get; }

    public Graph(int vertexCount, bool directed = false)
    {
        if (vertexCount < 0) throw new ArgumentOutOfRangeException(nameof(vertexCount));
        IsDirected = directed;
        _adj = new List<(int, int)>[vertexCount];
        for (int i = 0; i < vertexCount; i++) _adj[i] = new List<(int, int)>();
    }

    public void AddEdge(int from, int to, int weight = 1)
    {
        Validate(from); Validate(to);
        if (weight < 0) throw new ArgumentException("Negative weights are not supported.", nameof(weight));
        _adj[from].Add((to, weight));
        if (!IsDirected) _adj[to].Add((from, weight));
    }

    /// <summary>Breadth-first traversal order. O(V + E).</summary>
    public List<int> Bfs(int start)
    {
        Validate(start);
        var visited = new bool[VertexCount];
        var order = new List<int>();
        var queue = new CircularQueue<int>();

        visited[start] = true;
        queue.Enqueue(start);
        while (!queue.IsEmpty)
        {
            int v = queue.Dequeue();
            order.Add(v);
            foreach (var (to, _) in _adj[v])
            {
                if (visited[to]) continue;
                visited[to] = true;
                queue.Enqueue(to);
            }
        }
        return order;
    }

    /// <summary>Depth-first traversal order (iterative). O(V + E).</summary>
    public List<int> Dfs(int start)
    {
        Validate(start);
        var visited = new bool[VertexCount];
        var order = new List<int>();
        var stack = new ArrayStack<int>();

        stack.Push(start);
        while (!stack.IsEmpty)
        {
            int v = stack.Pop();
            if (visited[v]) continue;
            visited[v] = true;
            order.Add(v);

            // push neighbours in reverse so the smallest-index neighbour is visited first
            for (int i = _adj[v].Count - 1; i >= 0; i--)
                if (!visited[_adj[v][i].To]) stack.Push(_adj[v][i].To);
        }
        return order;
    }

    /// <summary>Shortest path lengths from source (Dijkstra with a min-heap). O((V + E) log V).
    /// Distances are long, so a sum of int weights cannot overflow. Unreachable vertices get long.MaxValue.</summary>
    public long[] Dijkstra(int source)
    {
        Validate(source);
        var dist = Enumerable.Repeat(long.MaxValue, VertexCount).ToArray();
        var heap = new MinHeap<(long Dist, int Vertex)>();

        dist[source] = 0;
        heap.Push((0, source));

        while (!heap.IsEmpty)
        {
            var (d, v) = heap.Pop();
            if (d > dist[v]) continue; // stale entry

            foreach (var (to, w) in _adj[v])
            {
                long nd = d + w;
                if (nd < dist[to])
                {
                    dist[to] = nd;
                    heap.Push((nd, to));
                }
            }
        }
        return dist;
    }

    /// <summary>Shortest path (sequence of vertices) by number of edges, or empty list if unreachable.</summary>
    public List<int> ShortestPathUnweighted(int from, int to)
    {
        Validate(from); Validate(to);
        var parent = Enumerable.Repeat(-1, VertexCount).ToArray();
        var visited = new bool[VertexCount];
        var queue = new Queue<int>();
        visited[from] = true;
        queue.Enqueue(from);

        while (queue.Count > 0)
        {
            int v = queue.Dequeue();
            if (v == to) break;
            foreach (var (next, _) in _adj[v])
            {
                if (visited[next]) continue;
                visited[next] = true;
                parent[next] = v;
                queue.Enqueue(next);
            }
        }

        if (!visited[to]) return new List<int>();
        var path = new List<int>();
        for (int v = to; v != -1; v = parent[v]) path.Add(v);
        path.Reverse();
        return path;
    }

    private void Validate(int v)
    {
        if (v < 0 || v >= VertexCount) throw new ArgumentOutOfRangeException(nameof(v), $"Vertex {v} does not exist.");
    }
}

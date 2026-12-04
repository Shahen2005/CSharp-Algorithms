using Algorithms.Core.Graphs;
using Algorithms.Core.Searching;

namespace Algorithms.Tests;

public class SearchTests
{
    private static readonly int[] Sorted = { 1, 3, 5, 7, 9, 11 };

    [Theory]
    [InlineData(1, 0)]
    [InlineData(7, 3)]
    [InlineData(11, 5)]
    [InlineData(4, -1)]
    public void Binary_search_finds_index(int target, int expected) =>
        Assert.Equal(expected, Search.Binary(Sorted, target));

    [Fact]
    public void Linear_search_works_on_unsorted() =>
        Assert.Equal(2, Search.Linear(new[] { "c", "a", "b" }, "b"));

    [Theory]
    [InlineData(0, 0)]
    [InlineData(6, 3)]
    [InlineData(100, 6)]
    public void LowerBound_returns_insert_position(int target, int expected) =>
        Assert.Equal(expected, Search.LowerBound(Sorted, target));
}

public class GraphTests
{
    //   0 — 1 — 3
    //   |   |
    //   2 — 4    5 (isolated)
    private static Graph Sample()
    {
        var g = new Graph(6);
        g.AddEdge(0, 1);
        g.AddEdge(0, 2);
        g.AddEdge(1, 3);
        g.AddEdge(1, 4);
        g.AddEdge(2, 4);
        return g;
    }

    [Fact]
    public void Bfs_visits_by_distance() =>
        Assert.Equal(new[] { 0, 1, 2, 3, 4 }, Sample().Bfs(0));

    [Fact]
    public void Dfs_goes_deep_first() =>
        Assert.Equal(new[] { 0, 1, 3, 4, 2 }, Sample().Dfs(0));

    [Fact]
    public void ShortestPath_unweighted()
    {
        var g = Sample();
        Assert.Equal(new[] { 0, 1, 3 }, g.ShortestPathUnweighted(0, 3));
        Assert.Empty(g.ShortestPathUnweighted(0, 5));
    }

    [Fact]
    public void Dijkstra_finds_cheapest_paths()
    {
        var g = new Graph(5, directed: true);
        g.AddEdge(0, 1, 10);
        g.AddEdge(0, 2, 3);
        g.AddEdge(2, 1, 4);
        g.AddEdge(1, 3, 2);
        g.AddEdge(2, 3, 8);

        var dist = g.Dijkstra(0);

        Assert.Equal(new[] { 0, 7, 3, 9, long.MaxValue }, dist);
    }

    [Fact]
    public void Dijkstra_does_not_overflow_on_large_weights()
    {
        var g = new Graph(3, directed: true);
        g.AddEdge(0, 1, int.MaxValue - 1);
        g.AddEdge(1, 2, 10);

        var dist = g.Dijkstra(0);

        Assert.Equal(new[] { 0L, int.MaxValue - 1L, int.MaxValue + 9L }, dist);
    }

    [Fact]
    public void ShortestPath_to_itself_is_single_vertex() =>
        Assert.Equal(new[] { 4 }, Sample().ShortestPathUnweighted(4, 4));

    [Fact]
    public void Unknown_vertex_is_rejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Sample().Bfs(6));

    [Fact]
    public void Negative_weight_is_rejected() =>
        Assert.Throws<ArgumentException>(() => new Graph(2).AddEdge(0, 1, -1));
}

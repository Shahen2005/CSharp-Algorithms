# C# Data Structures & Algorithms

Classic data structures and algorithms implemented from scratch in **C# / .NET 8**, covered by **xUnit** unit tests.
Every operation documents its time complexity.

## Contents

### Data structures — `src/Algorithms.Core/DataStructures`
| Structure | Key operations | Complexity |
|---|---|---|
| `DynamicArray<T>` | Add, Insert, RemoveAt, indexer | Add amortized O(1) |
| `SinglyLinkedList<T>` | AddFirst/AddLast, Remove, in-place Reverse | O(1) / O(n) |
| `ArrayStack<T>` | Push, Pop, Peek | amortized O(1) |
| `CircularQueue<T>` | Enqueue, Dequeue (ring buffer) | amortized O(1) |
| `BinarySearchTree<T>` | Insert, Contains, Remove, in-order & level-order traversal | O(log n) avg |
| `MinHeap<T>` | Push, Pop, Peek, custom comparer | O(log n) |

### Algorithms
- **Sorting** (`Sorting/`): Bubble, Insertion, Merge, Quick, Heap — all implement the `ISorter` interface (Strategy pattern) and accept a custom `IComparer<T>`
- **Searching** (`Searching/`): linear, binary, lower bound
- **Graphs** (`Graphs/`): adjacency list, BFS, DFS, unweighted shortest path, Dijkstra with a min-heap

## OOP concepts shown
- Generics with constraints (`where T : IComparable<T>`)
- Interfaces and polymorphism (`ISorter`, `IContainer<T>` shared by stack and queue)
- Abstract base class + Template Method (`SorterBase`)
- Encapsulation (private nodes, private setters)
- `IEnumerable<T>` / `yield return` iterators
- Explicit interface implementation

## Run

```bash
git clone https://github.com/Shahen2005/CSharp-Algorithms.git
cd CSharp-Algorithms
dotnet test
```

## Project structure

```
src/Algorithms.Core      class library
tests/Algorithms.Tests   xUnit tests (theories run every sorter against the same cases)
```

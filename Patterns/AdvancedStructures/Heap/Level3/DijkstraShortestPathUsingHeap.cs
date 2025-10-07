using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Heap.Level3
{
    internal class DijkstraShortestPathUsingHeap
    {
    }
}
/*
Here’s a clean **problem statement** for your `DijkstraShortestPathUsingHeap` class under
`Solve.Patterns.AdvancedStructures.Heap.Level3` 👇

---

## 🧩 **Problem Name:** Dijkstra’s Shortest Path using Heap

### **Problem Statement:**

Given a **weighted, directed graph** with `n` vertices (labeled `0` to `n-1`) and a list of edges
`edges[i] = [u, v, w]` representing an edge from `u` to `v` with weight `w`, compute the **shortest distance from a given source vertex `src` to all other vertices**.

> Use a **Min-Heap / Priority Queue** to implement Dijkstra efficiently.

---

### **Example 1:**

```text
Input:
n = 5
edges = [[0,1,2],[0,2,4],[1,2,1],[1,3,7],[2,4,3],[3,4,1]]
source = 0

Output: [0, 2, 3, 9, 6]
Explanation:
- Distance from 0 to 0 = 0
- Distance from 0 to 1 = 2
- Distance from 0 to 2 = 3 (0→1→2)
- Distance from 0 to 3 = 9 (0→1→3)
- Distance from 0 to 4 = 6 (0→1→2→4)
```

### **Example 2:**

```text
Input: n = 3
edges = [[0,1,5],[1,2,2],[0,2,9]]
source = 0
Output: [0, 5, 7]
```

---

### **Constraints:**

* `1 <= n <= 10^5`
* `0 <= edges.length <= 5 * 10^5`
* `0 <= w <= 10^4`
* Graph may contain cycles but **no negative weights**

---

### **Hint / Approach:**

1. Use a **Min-Heap (priority queue)** to always process the vertex with the **smallest tentative distance**.
2. Initialize distance array `dist[]` with `∞`, except `dist[src] = 0`.
3. Push `(distance, vertex)` into the heap.
4. While heap is not empty:

   * Pop `(d, u)` → for each neighbor `v` of `u`, relax the edge:

     ```
     if dist[u] + w(u,v) < dist[v]:
         dist[v] = dist[u] + w(u,v)
         push (dist[v], v) into heap
     ```
5. Heap ensures O((V + E) log V) complexity.

---

### ✅ **Variants / Bonus:**

* Find shortest path **from source to a target vertex**
* Dijkstra on **grid / maze** with weighted cells
* Compare with **Bellman-Ford** for negative edges

---

I can also provide a **ready-to-use C# skeleton** using `PriorityQueue<(int distance, int node), int>` if you want.

Do you want me to write that next?
 
*/
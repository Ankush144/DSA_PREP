using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.ShortestPaths.Level2
{
    internal class Dijkstra
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Dijkstra’s Shortest Path Algorithm**:

---

## **Problem Name:** Dijkstra’s Shortest Path

### **Problem Statement:**

Given a **weighted, directed graph** with `n` nodes labeled from `0` to `n-1` and a list of edges `edges = [u, v, w]` representing an edge from `u` to `v` with weight `w`, find the **shortest distance** from a given **source node** `src` to **all other nodes**.

* If a node is **unreachable**, its distance should be `∞` (or a sentinel value like `-1`).

---

### **Example 1:**

```
Input: n = 5, edges = [[0,1,2],[0,2,4],[1,2,1],[1,3,7],[2,4,3],[3,4,1]], src = 0
Output: [0,2,3,9,6]
Explanation:
- Distance from 0 to 0 = 0
- Distance from 0 to 1 = 2
- Distance from 0 to 2 = 3 (0→1→2)
- Distance from 0 to 3 = 9 (0→1→3)
- Distance from 0 to 4 = 6 (0→1→2→4)
```

### **Example 2:**

```
Input: n = 3, edges = [[0,1,5]], src = 0
Output: [0,5,∞]
```

---

### **Constraints:**

* `1 <= n <= 10^5`
* `1 <= edges.length <= 2*10^5`
* `0 <= u, v < n`
* `1 <= w <= 10^6`
* Graph may contain cycles but **no negative weight edges**

---

### **Follow-up / Hint:**

* Use **Dijkstra’s algorithm with a min-heap (priority queue)**:

  1. Initialize `dist[src] = 0` and all others to ∞.
  2. Push `(0, src)` into a min-heap.
  3. While heap is not empty:

     * Pop the node with minimum distance.
     * For each neighbor, relax the edge: if `dist[u] + w < dist[v]`, update `dist[v]` and push `(dist[v], v)` to heap.

* Time complexity: **O((V + E) log V)**

* Variants:

  * **Single-source shortest path in grid** (weighted)
  * **Reconstruct shortest paths**
  * **Multi-source shortest path**

---

✅ **Tip for Interviews:**

* Dijkstra is a **core shortest-path algorithm** for **graphs with non-negative weights**.
* Common variants include **grid shortest path, network routing, weighted maze, and road networks**.

---

If you want, I can continue with **all remaining Graph Shortest Path problems**, including:

* **Bellman-Ford**
* **Floyd-Warshall**
* **0-1 BFS / Weighted BFS**

Do you want me to do that?

*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.MST.Level1
{
    internal class Kruskal
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Kruskal’s Minimum Spanning Tree (general)**:

---

## **Problem Name:** Kruskal’s Minimum Spanning Tree

### **Problem Statement:**

Given a **connected, undirected, weighted graph** with `n` nodes labeled from `0` to `n-1` and a list of edges `edges`, each represented as `[u, v, w]` (edge from `u` to `v` with weight `w`), find the **minimum spanning tree (MST)** of the graph.

* Return the **total weight** of the MST.
* **Kruskal’s algorithm** is preferred, using **DSU** to detect cycles.

---

### **Example 1:**

```
Input: n = 4, edges = [[0,1,1],[0,2,3],[1,2,1],[1,3,4],[2,3,1]]
Output: 3
Explanation:
Edges in MST: [0,1,1], [1,2,1], [2,3,1]
Total weight = 1 + 1 + 1 = 3
```

### **Example 2:**

```
Input: n = 3, edges = [[0,1,10],[1,2,15],[0,2,5]]
Output: 15
Explanation:
Edges in MST: [0,2,5], [0,1,10]
Total weight = 5 + 10 = 15
```

---

### **Constraints:**

* `1 <= n <= 10^5`
* `1 <= edges.length <= 2 * 10^5`
* `edges[i].length == 3`
* `0 <= u, v < n`
* `1 <= w <= 10^6`
* The graph is connected

---

### **Follow-up / Hint:**

* **Kruskal’s Algorithm Steps:**

  1. Sort all edges by **weight** in ascending order.
  2. Initialize a **DSU (Union-Find)** with `parent[i] = i`.
  3. For each edge `[u,v,w]`:

     * If `Find(u) != Find(v)`, include edge in MST and `Union(u,v)`.
     * Otherwise, skip the edge (would form a cycle).
  4. Stop when **n-1 edges** are included.

* Time complexity: **O(E log E + E α(N))**, α(N) = inverse Ackermann function

---

✅ **Tip for Interviews:**

* Kruskal + DSU is a **core graph algorithm** for MST problems.
* Variants / Applications:

  * Count the number of distinct MSTs
  * Maximum spanning tree
  * Dynamic edge additions/removals

---

If you want, I can now **compile all Graph + DSU problems** into a **level-wise folder structure**, including:

* DFS/BFS (grid & graph)
* Topological Sort
* Shortest Paths
* MST / Kruskal / Prim
* DSU problems (Connected Components, Cycle Detection, Friend Circles, Dynamic Connectivity)

Do you want me to do that?
 
*/
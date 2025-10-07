using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.MST.Level1
{
    internal class Prim
    {
    }
}
/*
     Here’s a clear, interview-ready problem statement for **Prim’s Minimum Spanning Tree (MST):**

---

## **Problem Name:** Prim’s Minimum Spanning Tree

### **Problem Statement:**

Given a **connected, undirected, weighted graph** with `n` nodes labeled from `0` to `n-1` and a list of edges `edges`, each represented as `[u, v, w]` (edge from `u` to `v` with weight `w`), find the **minimum spanning tree (MST)** of the graph using **Prim’s algorithm**.

* Return the **total weight** of the MST.

---

### **Example 1:**

```
Input: n = 4, edges = [[0,1,1],[0,2,3],[1,2,1],[1,3,4],[2,3,1]]
Output: 3
Explanation:
- Edges in MST: [0,1,1], [1,2,1], [2,3,1]
- Total weight = 1 + 1 + 1 = 3
```

### **Example 2:**

```
Input: n = 3, edges = [[0,1,10],[1,2,15],[0,2,5]]
Output: 15
Explanation:
- Edges in MST: [0,2,5], [0,1,10]
- Total weight = 5 + 10 = 15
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

* **Prim’s Algorithm Steps:**

  1. Start with any node as the initial MST.
  2. Maintain a **priority queue (min-heap)** of edges connected to nodes in the MST.
  3. At each step, select the **edge with the minimum weight** that connects a new node to the MST.
  4. Add the node and edge to MST, update the priority queue with new edges from this node.
  5. Repeat until all nodes are included.

* Time complexity:

  * Using **min-heap / priority queue**: O(E log V)

---

✅ **Tip for Interviews:**

* Prim’s algorithm is **complementary to Kruskal**.
* Variants / Applications:

  * Dense graphs (Prim is often faster)
  * Find MST with constraints on edges
  * Incremental MST updates

---

If you want, I can now **compile all Graph + DSU + MST problems into a level-wise folder roadmap**, so your **complete Graphs interview prep structure** is ready.

Do you want me to do that?

*/
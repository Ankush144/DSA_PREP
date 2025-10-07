using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.ShortestPaths.Level3
{
    internal class BellmanFord
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Bellman-Ford Single Source Shortest Path**:

---

## **Problem Name:** Bellman-Ford Single Source Shortest Path

### **Problem Statement:**

Given a **weighted directed graph** with `n` nodes labeled from `0` to `n-1` and a list of edges `edges = [u, v, w]`, compute the **shortest distance from a source node `src`** to **all other nodes**.

* The graph **may contain negative edge weights**.
* If a **negative weight cycle** is reachable from the source, report it.

---

### **Example 1:**

```
Input: n = 5, edges = [[0,1,6],[0,2,7],[1,2,8],[1,3,5],[1,4,-4],[2,3,-3],[2,4,9],[3,1,-2],[4,3,7]], src = 0
Output: [0,2,7,4,-2]
Explanation:
- Shortest distances from node 0 to all nodes
```

### **Example 2 (Negative Cycle):**

```
Input: n = 3, edges = [[0,1,1],[1,2,-1],[2,0,-1]], src = 0
Output: "Graph contains a negative weight cycle"
```

---

### **Constraints:**

* `1 <= n <= 500` (typically smaller due to O(V*E) complexity)
* `1 <= edges.length <= 10^4`
* `-10^6 <= w <= 10^6`
* Graph may have **negative weights**, but no negative cycles for valid shortest paths.

---

### **Follow-up / Hint:**

* **Bellman-Ford Algorithm Steps:**

  1. Initialize `dist[src] = 0` and all others `∞`.
  2. Relax **all edges** `V-1` times:

     ```
     for each edge (u,v,w):
         if dist[u] + w < dist[v]:
             dist[v] = dist[u] + w
     ```
  3. Check for **negative cycles** by performing one more iteration:

     ```
     if any edge can still be relaxed → negative cycle exists
     ```

* Time complexity: **O(V * E)**

* Space complexity: **O(V)**

---

✅ **Tip for Interviews:**

* Bellman-Ford is used when **negative weights** are present.
* Variants include:

  * Detecting negative cycles
  * Longest paths in DAGs (use negated weights)
  * Grid with negative costs

---

If you want, I can continue with **Floyd-Warshall and 0-1 BFS**, so your **Graph + Shortest Paths roadmap** is fully complete and level-wise for interview prep.

Do you want me to continue?

 */
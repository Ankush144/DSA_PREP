using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.ShortestPaths.Level2
{
    internal class SingleSourceShortestPath
    {
    }
}
/*
  Here’s a clear, interview-ready problem statement for **Single Source Shortest Path (SSSP)**:

---

## **Problem Name:** Single Source Shortest Path (SSSP)

### **Problem Statement:**

Given a **weighted graph** with `n` nodes labeled from `0` to `n-1` and a list of edges `edges = [u, v, w]` representing an edge from node `u` to node `v` with weight `w`, compute the **shortest distance from a given source node `src`** to **all other nodes**.

* If a node is **unreachable**, return `∞` (or a sentinel value like `-1`).
* The graph **may have directed or undirected edges**.
* Edge weights can be **non-negative** (use Dijkstra) or **may include negatives** (use Bellman-Ford).

---

### **Example 1 (Non-negative weights):**

```
Input: n = 5, edges = [[0,1,2],[0,2,4],[1,2,1],[1,3,7],[2,4,3],[3,4,1]], src = 0
Output: [0,2,3,9,6]
```

### **Example 2 (Negative weights allowed, no negative cycles):**

```
Input: n = 3, edges = [[0,1,4],[1,2,-2]], src = 0
Output: [0,4,2]
```

---

### **Constraints:**

* `1 <= n <= 10^5`
* `1 <= edges.length <= 2*10^5`
* `0 <= u, v < n`
* `-10^6 <= w <= 10^6`
* For Dijkstra: `w >= 0`
* For Bellman-Ford: no negative cycles

---

### **Follow-up / Hint:**

* **Non-negative weights:** use **Dijkstra’s algorithm** with a min-heap:

  * O((V + E) log V) time

* **Graph may have negative weights:** use **Bellman-Ford algorithm**:

  * O(V * E) time

* **For all-pairs shortest path:** use **Floyd-Warshall**.

* Variants:

  * Reconstruct the **actual shortest path**, not just distance
  * Grid shortest path with weights
  * Multi-source shortest path

---

✅ **Tip for Interviews:**

* This is a **core graph pattern**.
* Frequently asked in:

  * Network routing problems
  * Weighted maze / grid problems
  * Graph optimization / transportation problems

---

If you want, I can continue with **remaining shortest path / BFS/DFS grid variants**, so your **Graphs + Shortest Paths folder roadmap** is complete and level-wise.

Do you want me to continue?
   
*/
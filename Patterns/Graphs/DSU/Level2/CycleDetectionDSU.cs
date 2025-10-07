using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DSU.Level2
{
    internal class CycleDetectionDSU
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Cycle Detection using DSU**:

---

## **Problem Name:** Cycle Detection in Undirected Graph using DSU

### **Problem Statement:**

Given an **undirected graph** with `n` nodes labeled from `0` to `n-1` and a list of edges `edges`, determine whether the graph contains a **cycle** using **Disjoint Set Union (DSU)**.

* A **cycle exists** if, while processing edges, two nodes of an edge already belong to the **same set**.
* Return `true` if there is a cycle, otherwise `false`.

---

### **Example 1:**

```
Input: n = 5, edges = [[0,1],[1,2],[2,3],[3,4]]
Output: false
Explanation: 
No cycles exist in the graph
```

### **Example 2:**

```
Input: n = 5, edges = [[0,1],[1,2],[2,3],[3,0],[3,4]]
Output: true
Explanation: 
Edge [3,0] connects nodes already in the same set → cycle exists
```

---

### **Constraints:**

* `1 <= n <= 10^5`
* `0 <= edges.length <= 10^5`
* `edges[i].length == 2`
* `0 <= edges[i][0], edges[i][1] < n`

---

### **Follow-up / Hint:**

* Use **DSU with path compression + union by rank**:

  1. Initialize `parent[i] = i` for all nodes.
  2. For each edge `[u,v]`:

     * If `Find(u) == Find(v)` → cycle detected.
     * Else, `Union(u,v)`.
* This approach is **more efficient** than DFS for large undirected graphs.

---

✅ **Tip for Interviews:**

* This is a **classic DSU application**.
* Variants:

  * Detect all cycles and list the edges
  * Detect cycles dynamically as edges are added
  * Combine with **MST (Kruskal’s Algorithm)**

---

If you want, I can continue with **Kruskal MST using DSU**, so your **DSU folder roadmap** will be fully covered.

Do you want me to continue?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DSU.Level1
{
    internal class ConnectedComponentsDSU
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Connected Components using DSU**:

---

## **Problem Name:** Connected Components using DSU

### **Problem Statement:**

Given an **undirected graph** with `n` nodes labeled from `0` to `n-1` and a list of edges `edges`, find the **number of connected components** using **Disjoint Set Union (DSU)**.

* Each node initially belongs to its **own set**.
* Merge nodes that are connected by an edge.
* Count the number of **unique sets** after processing all edges.

---

### **Example 1:**

```
Input: n = 5, edges = [[0,1],[1,2],[3,4]]
Output: 2
Explanation:
- Component 1: {0,1,2}
- Component 2: {3,4}
```

### **Example 2:**

```
Input: n = 5, edges = [[0,1],[1,2],[2,3],[3,4]]
Output: 1
Explanation:
All nodes are connected → single component
```

---

### **Constraints:**

* `1 <= n <= 10^5`
* `0 <= edges.length <= 10^5`
* `edges[i].length == 2`
* `0 <= edges[i][0], edges[i][1] < n`

---

### **Follow-up / Hint:**

* Use a **DSU data structure** with **path compression + union by rank**:

  1. Initialize `parent[i] = i` for all nodes.
  2. For each edge `[u,v]`, perform `union(u,v)`.
  3. Count the number of **distinct parents** at the end → number of connected components.

* This approach is **more efficient** than DFS/BFS for large graphs.

---

✅ **Tip for Interviews:**

* DSU-based connected components are frequently asked in **graph, MST, and network connectivity problems**.
* Variants include:

  * Dynamic addition/removal of edges
  * Connected components with weights
  * Cycle detection using DSU

---

If you want, I can continue with **Cycle Detection using DSU** next, so your **DSU folder roadmap** is complete.

Do you want me to continue?
 
*/
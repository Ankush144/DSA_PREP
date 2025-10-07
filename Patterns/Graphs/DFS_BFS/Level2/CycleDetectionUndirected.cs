using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DFS_BFS.Level2
{
    internal class CycleDetectionUndirected
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Cycle Detection in an Undirected Graph**:

---

## **Problem Name:** Cycle Detection in Undirected Graph

### **Problem Statement:**

Given an **undirected graph** represented as an adjacency list `graph` with `n` nodes labeled from `0` to `n-1`, determine if the graph contains a **cycle**.

* Return `true` if there is at least one cycle, otherwise return `false`.

---

### **Example 1:**

```
Input: n = 5, edges = [[0,1],[1,2],[2,3],[3,4]]
Output: false
Explanation:
No cycles in the graph
```

### **Example 2:**

```
Input: n = 5, edges = [[0,1],[1,2],[2,3],[3,0],[3,4]]
Output: true
Explanation:
There is a cycle: 0 → 1 → 2 → 3 → 0
```

---

### **Constraints:**

* `1 <= n <= 10^4`
* `0 <= edges.length <= 10^4`
* `edges[i].length == 2`
* `0 <= edges[i][0], edges[i][1] < n`
* No duplicate edges

---

### **Follow-up / Hint:**

* Can be solved using **DFS** or **BFS**:

  1. Maintain a `visited` array.
  2. For each unvisited node, perform DFS:

     * Pass the **parent node** along.
     * If a neighbor is visited and **not the parent** → cycle detected.
* Alternative approach: **DSU (Union-Find)**:

  * For each edge, if the two nodes are already in the same set → cycle exists.
  * Otherwise, union the sets.

---

✅ **Tip for Interviews:**

* This is a **fundamental graph problem** for connectivity and MST applications.
* Variants include:

  * Detect all cycles and list edges in cycles
  * Count number of cycles
  * Dynamic connectivity using DSU

---

If you want, I can continue with **Surrounded Regions**, **Topological Sort**, and **Shortest Path problems**, all in **interview-ready format**, so you have a full **DFS/BFS + Graph roadmap**.

Do you want me to continue?
 
*/
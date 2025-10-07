using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DFS_BFS.Level1
{
    internal class ConnectedComponents
    {
    }
}
/*
     Here’s a clear, interview-ready problem statement for **Connected Components in a Graph**:

---

## **Problem Name:** Number of Connected Components

### **Problem Statement:**

Given an **undirected graph** with `n` nodes labeled from `0` to `n-1` and a list of edges `edges`, find the **number of connected components** in the graph.

* A **connected component** is a set of nodes in which **any two nodes are connected** directly or indirectly, and **no additional nodes** outside the set are connected to it.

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
All nodes are connected directly or indirectly → 1 component
```

---

### **Constraints:**

* `1 <= n <= 10^4`
* `0 <= edges.length <= 10^4`
* `edges[i].length == 2`
* `0 <= edges[i][0], edges[i][1] < n`
* No duplicate edges, no self-loops

---

### **Follow-up / Hint:**

* Can be solved using **DFS** or **BFS**:

  1. Initialize `visited` array for all nodes.
  2. For each unvisited node, perform DFS/BFS and mark all reachable nodes as visited.
  3. Increment **component count** each time a new DFS/BFS starts.
* Alternative: Use **DSU (Union-Find)** to track connected components dynamically.

---

✅ **Tip for Interviews:**

* This is a **classic graph problem** and a foundation for MST, cycle detection, and DSU-based questions.
* Variants include **counting connected components in a 2D grid** (islands problem) or **dynamic connectivity**.

---

If you want, I can continue giving **problem statements for all other graph topics (DFS/BFS variants, Topo Sort, Shortest Path, MST, DSU)** in the same **interview-ready format**.

Do you want me to do that?

*/
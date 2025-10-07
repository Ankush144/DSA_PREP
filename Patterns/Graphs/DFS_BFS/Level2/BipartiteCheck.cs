using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DFS_BFS.Level2
{
    internal class BipartiteCheck
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Bipartite Graph Check**:

---

## **Problem Name:** Bipartite Graph Check

### **Problem Statement:**

Given an **undirected graph** `graph` represented as an adjacency list, determine if it is **bipartite**.

* A graph is **bipartite** if the nodes can be divided into **two disjoint sets** such that **no two nodes within the same set are adjacent**.
* Return `true` if the graph is bipartite, otherwise `false`.

---

### **Example 1:**

```
Input: graph = [[1,3],[0,2],[1,3],[0,2]]
Output: true
Explanation:
- Set 1: {0,2}
- Set 2: {1,3}
No adjacent nodes are in the same set
```

### **Example 2:**

```
Input: graph = [[1,2,3],[0,2],[0,1,3],[0,2]]
Output: false
Explanation:
- Cannot divide nodes into two sets without adjacent nodes being in the same set
```

---

### **Constraints:**

* `1 <= graph.length <= 100`
* `0 <= graph[i][j] < graph.length`
* No self-loops (`i != j`)
* No duplicate edges

---

### **Follow-up / Hint:**

* Can be solved using **DFS or BFS** with **coloring**:

  1. Assign a color (0 or 1) to a starting node.
  2. For each neighbor, assign the **opposite color**.
  3. If a neighbor already has the **same color** as current node → graph is **not bipartite**.
* If the graph is **disconnected**, apply BFS/DFS for each unvisited node.

---

✅ **Tip for Interviews:**

* This is a **classic graph coloring problem**.
* Variants include:

  * Check **k-partite graphs**
  * Bipartite **matching / maximum bipartite matching**
  * Connected components that are bipartite

---

If you want, I can continue with **Cycle Detection (Directed & Undirected)**, **Surrounded Regions**, and other **DFS/BFS grid + graph problems**, all in **interview-ready format**.

Do you want me to continue?
 
*/
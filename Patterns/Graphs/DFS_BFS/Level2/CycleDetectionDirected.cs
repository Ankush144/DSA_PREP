using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DFS_BFS.Level2
{
    internal class CycleDetectionDirected
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Cycle Detection in a Directed Graph**:

---

## **Problem Name:** Cycle Detection in Directed Graph

### **Problem Statement:**

Given a **directed graph** represented as an adjacency list `graph`, determine if the graph contains a **cycle**.

* Return `true` if there is at least one cycle in the graph, otherwise return `false`.

---

### **Example 1:**

```
Input: graph = [[1,2],[2,3],[3],[0]]
Output: true
Explanation:
There is a cycle: 0 → 1 → 2 → 3 → 0
```

### **Example 2:**

```
Input: graph = [[1,2],[2,3],[3],[]]
Output: false
Explanation:
No cycles in the graph
```

---

### **Constraints:**

* `1 <= graph.length <= 10^4`
* `0 <= graph[i][j] < graph.length`
* No self-loops in the input (i != j)

---

### **Follow-up / Hint:**

* Can be solved using **DFS + recursion stack**:

  1. Maintain a **visited array** and a **recursion stack**.
  2. For each node, perform DFS:

     * Mark node as visited and add to recursion stack.
     * If a neighbor is in the recursion stack → cycle detected.
     * Remove node from recursion stack after DFS finishes.
* Alternative approach: **Topological Sort / Kahn’s Algorithm**:

  * If the number of nodes processed < total nodes → cycle exists.

---

✅ **Tip for Interviews:**

* Essential for problems involving **dependency resolution**, **task scheduling**, and **course prerequisite checks**.
* Variants include:

  * Detect all cycles
  * Find the **actual cycle path**
  * Cycle detection in **weighted graphs**

---

If you want, I can continue with **Cycle Detection in Undirected Graph**, **Surrounded Regions**, and **other DFS/BFS grid + graph problems** in the same **interview-ready format**.

Do you want me to continue?
 
*/
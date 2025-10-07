using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.ShortestPaths.Level3
{
    internal class FloydWarshall
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Floyd-Warshall All-Pairs Shortest Path**:

---

## **Problem Name:** Floyd-Warshall Algorithm (All-Pairs Shortest Path)

### **Problem Statement:**

Given a **weighted directed graph** with `n` nodes labeled from `0` to `n-1` and a **weight matrix** `graph` (or list of edges `edges = [u, v, w]`), compute the **shortest distance between every pair of nodes**.

* If a node is **unreachable** from another, its distance should be `∞` (or a sentinel like `-1`).
* The graph **may contain negative edge weights**, but no **negative cycles**.

---

### **Example 1:**

```
Input: n = 4, edges = [[0,1,5],[0,3,10],[1,2,3],[2,3,1]]
Output: [
 [0,5,8,9],
 [∞,0,3,4],
 [∞,∞,0,1],
 [∞,∞,∞,0]
]
Explanation:
Shortest distances between all pairs of nodes
```

### **Example 2 (Negative weight):**

```
Input: n = 3, edges = [[0,1,4],[1,2,-2],[0,2,5]]
Output: [
 [0,4,2],
 [∞,0,-2],
 [∞,∞,0]
]
```

---

### **Constraints:**

* `1 <= n <= 500` (due to O(n^3) complexity)
* Edge weights can be **negative**, but **no negative cycles**
* Graph may be **directed or undirected**

---

### **Follow-up / Hint:**

* **Floyd-Warshall Algorithm Steps:**

  1. Initialize `dist[i][j] = w` if there is an edge `i → j` else `∞`
  2. Set `dist[i][i] = 0` for all `i`
  3. For each intermediate node `k`, update distances:

     ```
     for i in 0..n-1:
         for j in 0..n-1:
             if dist[i][k] + dist[k][j] < dist[i][j]:
                 dist[i][j] = dist[i][k] + dist[k][j]
     ```

* Time complexity: **O(n^3)**

* Space complexity: **O(n^2)**

* Can be used to **detect negative cycles** if `dist[i][i] < 0` for any `i`.

---

✅ **Tip for Interviews:**

* Floyd-Warshall is a **classic all-pairs shortest path** technique.
* Variants / Applications:

  * Transitive closure of a graph
  * Detecting shortest cycles
  * Graphs with negative weights

---

If you want, I can continue with **0-1 BFS / Weighted BFS** next, so your **complete Graph + Shortest Paths folder roadmap** is ready, fully level-wise for interviews.

Do you want me to continue?
 
*/
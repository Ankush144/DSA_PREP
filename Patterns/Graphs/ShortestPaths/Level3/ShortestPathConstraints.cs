using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.ShortestPaths.Level3
{
    internal class ShortestPathConstraints
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Shortest Path with Constraints**:

---

## **Problem Name:** Shortest Path with Constraints

### **Problem Statement:**

Given a **weighted directed graph** with `n` nodes labeled from `0` to `n-1` and a list of edges `edges = [u, v, w]`, compute the **shortest path** from a **source node** `src` to a **target node** `dst` under certain **constraints**:

1. You may be limited by **maximum number of edges** or **hops**.
2. Certain edges may be **forbidden**.
3. Some nodes or edges may have **additional cost modifiers**.

Return the **minimum path cost** satisfying the constraints, or `-1` if no valid path exists.

---

### **Example 1 (Max K edges / hops):**

```
Input: n = 4, edges = [[0,1,100],[1,2,100],[0,2,500],[2,3,100]], src = 0, dst = 3, maxHops = 2
Output: 600
Explanation:
- Path 0 → 2 → 3 has cost 600
- Path 0 → 1 → 2 → 3 exceeds maxHops → not allowed
```

### **Example 2 (Forbidden edges):**

```
Input: n = 3, edges = [[0,1,1],[1,2,2],[0,2,5]], src = 0, dst = 2, forbiddenEdges = [[0,2]]
Output: 3
Explanation:
- Edge 0→2 is forbidden, so the shortest allowed path is 0→1→2
```

---

### **Constraints:**

* `1 <= n <= 10^4`
* `1 <= edges.length <= 10^5`
* `0 <= u, v < n`
* `1 <= w <= 10^6`
* Constraints may include: maximum hops, forbidden edges, node/edge restrictions

---

### **Follow-up / Hint:**

* **Approach:**

  1. Modify **Dijkstra / BFS / Bellman-Ford** to consider constraints:

     * Track **hops / edge count**
     * Skip **forbidden edges**
     * Adjust cost if some edges/nodes have modifiers
  2. Use a **priority queue** (min-heap) to always expand the path with minimum cost
  3. Stop when reaching the **target node** under constraints

* Variants include:

  * Shortest path with exactly `k` edges
  * Shortest path avoiding certain nodes/edges
  * Cheapest flights with maximum stops

---

✅ **Tip for Interviews:**

* These problems combine **graph shortest path algorithms** with **constraints**, testing **adaptation of classic algorithms**.
* Common in: **network routing, flight pricing, transport optimization**

---

If you want, I can now **compile all your Graph + BFS/DFS + Shortest Path + MST + DSU problems into a full level-wise folder structure**, ready for interview practice.

Do you want me to do that?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.MST.Level3
{
    internal class MSTWithConstraints
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Minimum Spanning Tree with Constraints**:

---

## **Problem Name:** Minimum Spanning Tree with Constraints

### **Problem Statement:**

You are given a **connected, undirected, weighted graph** with `n` nodes labeled from `0` to `n-1` and a list of edges `edges = [u, v, w]`. Additionally, you are given a set of **constraints**:

1. Some edges are **mandatory** and must be included in the MST.
2. Some edges are **forbidden** and cannot be included in the MST.

Your task is to **compute the MST with these constraints** and return its **total weight**.

* If it is **impossible** to construct an MST that satisfies the constraints, return `-1`.

---

### **Example 1:**

```
Input: n = 4, edges = [[0,1,1],[0,2,3],[1,2,1],[1,3,4],[2,3,1]]
MandatoryEdges = [[0,1]]
ForbiddenEdges = [[1,3]]

Output: 3
Explanation:
- Must include edge [0,1,1]
- Cannot include edge [1,3,4]
- MST edges chosen: [0,1,1], [1,2,1], [2,3,1]
- Total weight = 3
```

### **Example 2:**

```
Input: n = 3, edges = [[0,1,1],[1,2,2],[0,2,3]]
MandatoryEdges = [[0,2]]
ForbiddenEdges = [[0,1]]

Output: -1
Explanation:
- Mandatory edge [0,2] included
- Forbidden edge [0,1] cannot be included
- Cannot connect all nodes → impossible
```

---

### **Constraints:**

* `1 <= n <= 10^4`
* `1 <= edges.length <= 2 * 10^5`
* `0 <= u, v < n`
* `1 <= w <= 10^6`
* Graph is initially connected

---

### **Follow-up / Hint:**

* **Approach using Kruskal + DSU:**

  1. Include all **mandatory edges** first; union their nodes.
  2. Ignore **forbidden edges** during the MST building.
  3. Process remaining edges in **ascending weight order**, adding them if they connect two different components.
  4. Check if all nodes are connected at the end.

* **Edge Cases:**

  * Mandatory edges forming a cycle → impossible
  * Forbidden edges disconnecting the graph → impossible

---

✅ **Tip for Interviews:**

* MST with constraints is a **harder MST variant**, often appearing in **network design and competitive programming**.
* Variants include:

  * Maximal spanning tree with constraints
  * Budgeted MST
  * Dynamic addition/removal of mandatory/forbidden edges

---

If you want, I can now **compile your complete Graph + DSU + MST problem roadmap**, **level-wise**, covering everything from **DFS/BFS → Topo Sort → Shortest Paths → MST (Kruskal, Prim, constraints) → DSU problems**, ready for interview practice.

Do you want me to do that?
 
*/
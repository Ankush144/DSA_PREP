using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DSU.Level1
{
    internal class BasicDSU
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Basic Disjoint Set Union (DSU / Union-Find):**

---

## **Problem Name:** Basic DSU (Disjoint Set Union)

### **Problem Statement:**

Implement a **Disjoint Set Union (DSU)** data structure to efficiently support the following operations on `n` elements labeled from `0` to `n-1`:

1. **Union(x, y):** Merge the sets containing elements `x` and `y`.
2. **Find(x):** Return the **representative (parent)** of the set containing element `x`.

* Use **path compression** and optionally **union by rank/size** to optimize operations.

---

### **Example Usage:**

```
Input: n = 5
Operations:
- Union(0,1)
- Union(1,2)
- Find(0) → returns 0 or 2 (representative of the set)
- Find(2) → returns 0 or 2 (same set as 0)
- Union(3,4)
- Find(3) → returns 3 or 4
Output: DSU behaves correctly, merging sets and finding representatives
```

---

### **Constraints:**

* `1 <= n <= 10^5`
* Number of operations ≤ 10^5
* `0 <= x, y < n`

---

### **Follow-up / Hint:**

* Use an **array `parent[]`** to track the representative of each element.
* **Path Compression:** When performing `Find(x)`, set `parent[x] = Find(parent[x])` to flatten the tree.
* **Union by Rank/Size:** Always attach the **smaller tree under the larger tree** to reduce height.
* Time complexity per operation is **amortized O(α(n))**, where α(n) is the inverse Ackermann function.

---

✅ **Tip for Interviews:**

* DSU is a **core tool for graph connectivity, cycle detection, and MST problems**.
* Variants / Applications:

  * Count **connected components**
  * **Detect cycles in undirected graphs**
  * **Kruskal’s MST**
  * **Friend circles / accounts merge**

---

If you want, I can continue with **DSU-based problem statements** like:

* **Connected Components using DSU**
* **Cycle Detection using DSU**
* **Kruskal MST using DSU**

Do you want me to continue?
 
*/
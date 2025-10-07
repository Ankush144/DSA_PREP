using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DSU.Level3
{
    internal class DynamicConnectivityQueries
    {
    }
}
/*
     
    Here’s a clear, interview-ready problem statement for **Dynamic Connectivity Queries using DSU**:

---

## **Problem Name:** Dynamic Connectivity Queries

### **Problem Statement:**

You are given `n` nodes numbered from `0` to `n-1` and a sequence of **queries** of two types:

1. **Union(u, v):** Connect nodes `u` and `v`.
2. **Connected(u, v):** Check if nodes `u` and `v` are in the **same connected component**.

* Initially, each node is in its **own set**.
* For each `Connected(u, v)` query, return `true` if the nodes are connected, otherwise `false`.

---

### **Example 1:**

```
Input: n = 5
Queries = [
  ["Union", 0, 1],
  ["Union", 1, 2],
  ["Connected", 0, 2],
  ["Connected", 0, 3],
  ["Union", 3, 4],
  ["Connected", 3, 4]
]

Output: [true, false, true]
Explanation:
- Union(0,1) → connect 0 & 1
- Union(1,2) → connect 1 & 2 → 0,1,2 connected
- Connected(0,2) → true
- Connected(0,3) → false
- Union(3,4) → connect 3 & 4
- Connected(3,4) → true
```

---

### **Constraints:**

* `1 <= n <= 10^5`
* Number of queries ≤ 10^5
* `0 <= u, v < n`

---

### **Follow-up / Hint:**

* Use **DSU (Union-Find)** with **path compression + union by rank**:

  1. Initialize `parent[i] = i` for all nodes.
  2. For **Union(u,v)**, merge their sets.
  3. For **Connected(u,v)**, check if `Find(u) == Find(v)`.
* This allows **efficient dynamic connectivity checks** in **amortized O(α(n)) per operation**.

---

✅ **Tip for Interviews:**

* Dynamic connectivity is used in:

  * Network connectivity problems
  * MST edge additions
  * Real-time connectivity in games or social networks
* Variants:

  * Undo operations (rollback DSU)
  * Weighted connections

---

This completes your **DSU-focused problem set**:

* **Basic DSU**
* **Connected Components**
* **Cycle Detection**
* **Friend Circles**
* **Kruskal MST** (still pending if you want)
* **Dynamic Connectivity Queries**

I can now **compile all your Graph + DSU problem statements into a full level-wise folder roadmap** like we did for Linked Lists and Stacks/Queues, if you want.

Do you want me to do that?
 
*/
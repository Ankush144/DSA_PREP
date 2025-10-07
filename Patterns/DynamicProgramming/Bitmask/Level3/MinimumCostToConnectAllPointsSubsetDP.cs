using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Bitmask.Level3
{
    internal class MinimumCostToConnectAllPointsSubsetDP
    {
    }
}
/*
    Here’s a clear **interview-ready problem statement** for your class `MinimumCostToConnectAllPointsSubsetDP` for **Level 3 Bitmask / Subset DP**:

---

## **Problem Name:** Minimum Cost to Connect All Points

### **Problem Statement:**

You are given `N` points in a 2D plane, `points[i] = [x, y]`.

* You want to **connect all points** such that every point is reachable.
* The **cost** to connect two points `[x1, y1]` and `[x2, y2]` is their **Manhattan distance**:

  ```
  cost = |x1 - x2| + |y1 - y2|
  ```
* Find the **minimum total cost** to connect all points.

> Hint: Solve this using **Subset DP / Bitmask DP**: track which points are already connected and incrementally add points to minimize total cost.

---

### **Example 1:**

```
Input: points = [[0,0],[2,2],[3,10],[5,2],[7,0]]
Output: 20
Explanation:
- One way to connect all points with minimum cost 20
```

### **Example 2:**

```
Input: points = [[0,0],[1,1],[1,0],[0,1]]
Output: 4
```

---

### **Constraints:**

* `1 <= N <= 16` → small enough for subset DP
* `-10^6 <= points[i][j] <= 10^6`

---

### **Hint / Approach:**

* **DP State:**

  * `dp[mask]` = minimum cost to connect the points represented by `mask`
  * `mask` = bitmask representing which points are **already connected**
* **Transition:**

  ```
  dp[mask | (1 << j)] = min(dp[mask | (1 << j)], dp[mask] + cost[i][j])
  ```

  * Try connecting **unconnected points** `j` to the set of points in `mask`
* **Time Complexity:** `O(N^2 × 2^N)` → feasible for N ≤ 16

---

✅ **Tip for Interviews:**

* This is a **subset DP / bitmask problem** similar to **TSP**.
* Variants include:

  * Euclidean distance instead of Manhattan
  * Connecting with additional constraints

---

If you want, I can **also provide a C# DP + Bitmask skeleton code** inside your class for **MinimumCostToConnectAllPointsSubsetDP**, ready to implement.

Do you want me to do that?

*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Bitmask.Level2
{
    internal class TravellingSalesmanProblemTSPSmallN
    {
    }
}
/*
    Here’s a clear, interview-ready **problem statement** for your class `TravellingSalesmanProblemTSPSmallN`:

---

## **Problem Name:** Travelling Salesman Problem (TSP) – Small N

### **Problem Statement:**

You are given `N` cities labeled from `0` to `N-1` and a **distance matrix** `dist[i][j]` representing the cost to travel from city `i` to city `j`.

* You must **start at city 0**, visit **each city exactly once**, and return to city 0.
* Find the **minimum total travel cost**.

---

### **Example 1:**

```
Input: N = 4
dist = [
  [0, 10, 15, 20],
  [10, 0, 35, 25],
  [15, 35, 0, 30],
  [20, 25, 30, 0]
]
Output: 80
Explanation:
- One optimal route: 0 → 1 → 3 → 2 → 0, total cost = 10+25+30+15 = 80
```

### **Example 2:**

```
Input: N = 3
dist = [
  [0, 1, 5],
  [1, 0, 2],
  [5, 2, 0]
]
Output: 8
Explanation:
- Route: 0 → 1 → 2 → 0, total cost = 1 + 2 + 5 = 8
```

---

### **Constraints:**

* `1 <= N <= 20` → small enough for bitmask DP
* `0 <= dist[i][j] <= 10^6`
* `dist[i][i] = 0`

---

### **Hint / Approach:**

* Use **DP + Bitmask**:

  * **State:** `dp[mask][i]` = minimum cost to visit cities in `mask`, ending at city `i`
  * **Transition:**

    ```
    dp[mask | (1<<j)][j] = min(dp[mask | (1<<j)][j], dp[mask][i] + dist[i][j])
    ```
  * `mask` encodes which cities are already visited
* Time complexity: **O(N × 2^N)** → feasible for N ≤ 20

---

✅ **Tip for Interviews:**

* This is the **classic DP + Bitmask problem**.
* Variants include: optional cities, different starting points, multiple salesmen.

---

If you want, I can also **write the C# DP + Bitmask skeleton code for this TSP problem inside your class** so you can start solving it immediately.

Do you want me to do that?
 
*/
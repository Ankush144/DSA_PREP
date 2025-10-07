using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.GridOrMatrix.Level2
{
    internal class CherryPickup
    {
    }
}
/*
    Here’s a clear **problem statement** for your `CherryPickup` class in **Grid / Advanced DP / Level 3**:

---

## **Problem Name:** Cherry Pickup

### **Problem Statement:**

You are given an `n x n` grid filled with integers:

* `0` = empty cell
* `1` = cell contains a cherry
* `-1` = cell is blocked

Your task is to **collect the maximum number of cherries** by following these rules:

1. **Start** at the **top-left corner** `(0,0)` and **reach the bottom-right corner** `(n-1,n-1)` moving **only down or right**.
2. After reaching the bottom-right corner, **return to the top-left corner** moving **only up or left**.
3. **Cherries picked once are removed** (cannot be picked again).
4. **Blocked cells (-1)** cannot be entered.

Return the **maximum number of cherries you can collect**.

---

### **Example 1:**

```
Input: grid = [
  [0,1,-1],
  [1,0,-1],
  [1,1, 1]
]
Output: 5
Explanation:
- Path 1: (0,0)->(0,1)->(1,1)->(2,1)->(2,2)
- Picked cherries = 4
- Return path: (2,2)->(2,1)->(1,1)->(0,1)->(0,0)
- Picked cherries = 1 more
- Total cherries = 5
```

### **Example 2:**

```
Input: grid = [
  [1,1,-1],
  [1,-1,1],
  [-1,1,1]
]
Output: 0
Explanation: No valid path exists
```

---

### **Constraints:**

* `1 <= n <= 50`
* `grid[i][j]` is `-1`, `0`, or `1`

---

### **Hint / Approach:**

* This is an **advanced 2D DP problem**.
* **Observation:** Both trips can be modeled as **two people starting from (0,0) to (n-1,n-1)** at the same time.
* **DP state:**

  ```
  dp[r1][c1][r2] = max cherries collected when
  person1 at (r1,c1) and person2 at (r2, c2)
  where c2 = r1 + c1 - r2
  ```
* Use **memoization** to handle overlapping subproblems.
* Time complexity: `O(n^3)`

---

✅ **Tip for Interviews:**

* Teaches **advanced grid DP, state compression, and overlapping path DP**.
* Variants:

  * Single trip with return
  * Obstacles and negative weights

---

If you want, I can **write a ready-to-use C# DP solution skeleton** for `CherryPickup` using **3D DP with memoization**, ready for practice.

Do you want me to do that?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.GridOrMatrix.Level3
{
    internal class GridWithObstaclesAndMultipleConstraints
    {
    }
}
/*
Here’s a clear **problem statement** for your `GridWithObstaclesAndMultipleConstraints` class in **Grid / Advanced DP / Level 3**:

---

## **Problem Name:** Grid With Obstacles and Multiple Constraints

### **Problem Statement:**

You are given an `m x n` grid where each cell may contain:

* `0` = empty cell
* `-1` = obstacle (cannot step on)
* `positive integer` = cost or reward

Your task is to **navigate from the top-left corner `(0,0)` to the bottom-right corner `(m-1,n-1)`** under the following constraints:

1. You can **move only right or down** (or optionally diagonal if allowed).
2. You may need to **collect rewards, minimize/maximize cost, or avoid obstacles**.
3. There could be **additional constraints**, e.g.,

   * Limit on the maximum steps you can take
   * Limited health or energy
   * Must pass through certain cells

Return the **optimal path value** according to the problem variant (max sum, min cost, or number of paths).

---

### **Example 1:**

```
Input: grid = [
  [0, 1, -1],
  [1, 0, 2],
  [0, 1, 0]
]
Output: 4
Explanation:
- One possible path: (0,0) → (1,0) → (1,1) → (2,1) → (2,2)
- Sum = 0+1+0+1+2 = 4
- Cannot step on (-1)
```

### **Example 2:**

```
Input: grid = [
  [0, -1],
  [1, 0]
]
Output: 1
Explanation:
- Only valid path: (0,0) → (1,0) → (1,1)
- Sum = 0 + 1 + 0 = 1
```

---

### **Constraints:**

* `1 <= m, n <= 50-200` (depending on variant)
* `grid[i][j]` can be negative, zero, or positive
* Obstacles are represented as `-1`

---

### **Hint / Approach:**

* This is an **advanced 2D DP problem with constraints**.
* **Recurrence (general form):**

  ```
  dp[i][j] = max/min(dp[i-1][j], dp[i][j-1], ...) + grid[i][j]
  ```

  * Skip cells with obstacles (`grid[i][j] == -1`)
* For additional constraints, incorporate them into the **DP state** (e.g., remaining steps, health, or visited cells).
* Use **memoization** for DFS + DP variants.

---

✅ **Tip for Interviews:**

* This teaches **grid DP with multiple conditions and state compression**.
* Variants include:

  * Collect maximum cherries or coins
  * Avoid traps or obstacles
  * Path with exactly K steps or limited energy

---

I can also **write a ready-to-use C# DP solution skeleton** for `GridWithObstaclesAndMultipleConstraints` with **obstacle handling and state DP**, ready to implement for practice.

Do you want me to do that?
 
*/
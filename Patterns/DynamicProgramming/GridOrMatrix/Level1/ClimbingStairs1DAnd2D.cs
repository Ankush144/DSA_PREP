using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.GridOrMatrix.Level1
{
    internal class ClimbingStairs1DAnd2D
    {
    }
}
/*
    Here’s a clear **problem statement** for your `ClimbingStairs1DAnd2D` class in **Fibonacci / Level 2 DP**:

---

## **Problem Name:** Climbing Stairs 1D & 2D Variants

### **Problem Statement:**

**1D Variant:**
You are climbing a staircase with `n` steps.

* You can take **1 or 2 steps** at a time.
* Find **how many distinct ways** you can reach the top.

**2D Variant (Grid Variant):**
A robot is located at the **top-left corner** of an `m x n` grid (position `(0,0)`).

* The robot can **only move down or right** at any point in time.
* Find **how many possible unique paths** the robot can take to reach the bottom-right corner `(m-1, n-1)`.

> These are **classic Fibonacci-like DP problems**, 1D for stairs, 2D for grid paths.

---

### **Example 1 (1D):**

```
Input: n = 3
Output: 3
Explanation:
Ways: 1+1+1, 1+2, 2+1
```

### **Example 2 (2D):**

```
Input: m = 3, n = 2
Output: 3
Explanation:
1. Right → Down → Down
2. Down → Down → Right
3. Down → Right → Down
```

---

### **Constraints:**

* 1D: `1 <= n <= 45`
* 2D: `1 <= m, n <= 100`

---

### **Hint / Approach:**

**1D Staircase:**

* `dp[i] = dp[i-1] + dp[i-2]`

**2D Grid:**

* `dp[i][j] = dp[i-1][j] + dp[i][j-1]`

* Both can be **optimized with rolling variables** for space efficiency.

---

✅ **Tip for Interviews:**

* These problems teach **Fibonacci-like DP recurrence in 1D and 2D**.
* Variants include:

  * K-step stairs
  * Grids with obstacles
  * Minimum path sum instead of counting paths

---

If you want, I can **write a ready-to-use C# DP solution skeleton** for both 1D and 2D variants in this class, optimized for practice.

Do you want me to do that?

*/
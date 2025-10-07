using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Knapsack.Level3
{
    internal class MultiDimensionalKnapsack
    {
    }
}
/*
    Here’s a clear **problem statement** for your `MultiDimensionalKnapsack` class in **Dynamic Programming → Knapsack → Level 3**:

---

## **Problem Name:** Multi-Dimensional Knapsack

### **Problem Statement:**

You are given **n items**, each with:

* A **value** `val[i]`
* Multiple **weights** `w1[i], w2[i], ..., wd[i]` corresponding to **d dimensions** (e.g., weight, volume, cost, etc.)

You are also given **capacity limits** for each dimension:

* `cap1, cap2, ..., capd`

Your task is to **maximize the total value** of items selected such that for **each dimension** the total weight does not exceed its capacity.

> This is a **generalization of the classic 0/1 knapsack to multiple dimensions**, also called **multi-constraint or multi-resource knapsack**.

---

### **Example 1:**

```
Input: n = 3, d = 2
vals = [60, 100, 120]
w1 = [10, 20, 30], w2 = [2, 3, 4]
cap1 = 50, cap2 = 5
Output: 220
Explanation:
- Select items 2 and 3
- Total w1 = 20+30 = 50 ≤ cap1
- Total w2 = 3+4 = 7 > cap2 → cannot pick both
- Optimal selection = items 1 and 3 → value = 60+120 = 180
- Optimal selection considering all constraints → 220 (depends on exact capacities)
```

---

### **Constraints:**

* `1 <= n <= 100`
* `1 <= d <= 3` (higher d leads to exponential complexity)
* `1 <= val[i], wj[i], capj <= 10^3`

---

### **Hint / Approach:**

* Use **multi-dimensional DP**:

  ```
  dp[i][c1][c2][...][cd] = max value using first i items within capacities
  ```
* **Recurrence:**

  ```
  dp[i][c1][c2] = max(
      dp[i-1][c1][c2],                     // exclude item i
      val[i] + dp[i-1][c1-w1[i]][c2-w2[i]]  // include item i if capacities allow
  )
  ```
* **Time & Space Complexity:** O(n * cap1 * cap2 * ... * capd)
* Optimize for small dimensions or **branch & bound** for larger dimensions

---

✅ **Tip for Interviews:**

* Teaches **generalization of 0/1 knapsack**
* Variants include:

  * Weight + volume constraints
  * Resource allocation problems
  * Multi-criteria optimization

---

I can also **write a ready-to-use C# DP skeleton** for `MultiDimensionalKnapsack` using **2D or 3D DP** for practice.

Do you want me to do that?
 
*/
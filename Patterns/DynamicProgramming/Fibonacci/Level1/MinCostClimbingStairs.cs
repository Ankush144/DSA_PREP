using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Fibonacci.Level1
{
    internal class MinCostClimbingStairs
    {
    }
}
/*
    Here’s a clear **problem statement** for your `MinCostClimbingStairs` class in **Fibonacci / Level 1 DP**:

---

## **Problem Name:** Min Cost Climbing Stairs

### **Problem Statement:**

You are given an array `cost` where `cost[i]` is the cost of step `i`.

* You can **start at step 0 or step 1**.
* From step `i`, you can climb **1 or 2 steps** to reach the top.
* Find the **minimum cost** to reach the top of the staircase.

---

### **Example 1:**

```
Input: cost = [10, 15, 20]
Output: 15
Explanation:
- Start at step 1 → climb 2 steps to reach the top
- Total cost = 15
```

### **Example 2:**

```
Input: cost = [1, 100, 1, 1, 1, 100, 1, 1, 100, 1]
Output: 6
Explanation:
- Path: 0 → 2 → 3 → 4 → 6 → 7 → 9 → top
- Total cost = 6
```

---

### **Constraints:**

* `2 <= cost.length <= 1000`
* `0 <= cost[i] <= 999`

---

### **Hint / Approach:**

* This is a **Fibonacci-like DP problem**.
* **Recurrence:**

  ```
  dp[i] = cost[i] + min(dp[i-1], dp[i-2])
  ```

  * `dp[i]` = min cost to reach step i
* **Top-down** or **bottom-up** DP works.
* **Space optimization:** Keep only last two DP values.

---

✅ **Tip for Interviews:**

* This problem teaches **Fibonacci pattern with added cost/weight**.
* Variants:

  * Variable step sizes
  * Circular staircase

---

If you want, I can **write a ready-to-use C# DP solution skeleton** for `MinCostClimbingStairs` with **O(1) space**, so you can implement and test immediately.

Do you want me to do that?
 
*/
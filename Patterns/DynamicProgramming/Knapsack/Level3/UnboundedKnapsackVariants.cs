using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Knapsack.Level3
{
    internal class UnboundedKnapsackVariants
    {
    }
}
/*
    Here’s a clear **problem statement** for your `UnboundedKnapsackVariants` class in **Dynamic Programming → Knapsack → Level 3**:

---

## **Problem Name:** Unbounded Knapsack Variants

### **Problem Statement:**

You are given:

* `n` items, each with a **value** `val[i]` and **weight** `wt[i]`
* A **knapsack of capacity** `W`

You can take **an unlimited number of each item**.

* Your task is to **maximize the total value** without exceeding the knapsack capacity.

> This is the **unbounded knapsack problem**. Variants include counting the **number of ways**, **exactly filling capacity**, or **minimizing cost**.

---

### **Example 1:**

```
Input: W = 8, wt = [1, 3, 4], val = [10, 40, 50]
Output: 110
Explanation:
- Take items: 2×item3 (4+4=8) → value = 50+50=100
- Take items: 2×item2 + 2×item1 → 40+40+10+10=100
- Optimal value = 110
```

### **Example 2 (Variant – Count Ways):**

```
Input: W = 5, wt = [1,2,3]
Output: 5
Explanation:
- Number of ways to fill knapsack: [1,1,1,1,1], [2,1,1,1], [2,2,1], [3,2], [3,1,1]
```

---

### **Constraints:**

* `1 <= n <= 100`
* `1 <= W <= 10^4`
* `1 <= wt[i], val[i] <= 10^4`

---

### **Hint / Approach:**

* Use **DP 1D array**:

  ```
  dp[w] = maximum value achievable for weight w
  ```
* **Recurrence:**

  ```
  dp[w] = max(dp[w], val[i] + dp[w - wt[i]]) for all items i if w >= wt[i]
  ```
* Variants include:

  * Count total ways: sum(dp[w - wt[i]])
  * Minimize coins or weights to reach exact capacity
* **Time Complexity:** O(n*W)

---

✅ **Tip for Interviews:**

* Teaches **unbounded knapsack and its variants**
* Variants include:

  * Rod cutting
  * Coin change (min coins or count ways)
  * Fill knapsack exactly

---

I can also **write a ready-to-use C# DP skeleton** for `UnboundedKnapsackVariants` using **1D DP** for both **max value** and **counting ways**.

Do you want me to do that?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Knapsack.Level1
{
    internal class Knapsack
    {
    }
}
/*
    Here’s a clear **problem statement** for your `Knapsack` class in **Dynamic Programming → Knapsack → Level 1**:

---

## **Problem Name:** 0/1 Knapsack

### **Problem Statement:**

You are given:

* `n` items, each with a **weight** `wt[i]` and **value** `val[i]`.
* A knapsack with **capacity `W`**.

Your task is to **maximize the total value** of items you can put into the knapsack **without exceeding the capacity**.

* You can **either take an item completely or leave it** (0/1 knapsack).

---

### **Example 1:**

```
Input: W = 50, wt = [10, 20, 30], val = [60, 100, 120]
Output: 220
Explanation:
- Take items 2 and 3 (weight 20+30=50, value 100+120=220)
```

### **Example 2:**

```
Input: W = 5, wt = [1, 2, 3], val = [10, 20, 30]
Output: 50
Explanation:
- Take items 2 and 3 (weight 2+3=5, value 20+30=50)
```

---

### **Constraints:**

* `1 <= n <= 1000`
* `1 <= W <= 10^5`
* `1 <= wt[i], val[i] <= 10^4`

---

### **Hint / Approach:**

* Use **DP**:

  ```
  dp[i][w] = max value achievable using first i items with capacity w
  ```
* **Recurrence:**

  ```
  dp[i][w] = dp[i-1][w]                   if wt[i-1] > w
  dp[i][w] = max(dp[i-1][w], val[i-1] + dp[i-1][w - wt[i-1]])  otherwise
  ```
* **Optimize space** to O(W) using 1D array.

---

✅ **Tip for Interviews:**

* Teaches **classic 0/1 knapsack DP**.
* Variants include:

  * Unbounded knapsack (items can be taken multiple times)
  * Subset sum
  * Partition equal subset sum

---

I can also **write a ready-to-use C# DP skeleton** for `Knapsack` with **1D and 2D DP versions**, ready for implementation.

Do you want me to do that?
 
*/
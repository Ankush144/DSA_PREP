using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Interval.Level3
{
    internal class WeightedIntervalScheduling
    {
    }
}
/*
    Here’s a clear **problem statement** for your `WeightedIntervalScheduling` class in **Interval DP / Level 2–3**:

---

## **Problem Name:** Weighted Interval Scheduling

### **Problem Statement:**

You are given a set of **n jobs**, where each job has:

* `start[i]` = start time
* `end[i]` = end time
* `profit[i]` = profit for completing the job

Your task is to **select a subset of non-overlapping jobs** such that the **total profit is maximized**.

> This is a **classic interval DP / scheduling problem**, often solved with **DP + binary search**.

---

### **Example 1:**

```
Input: start = [1, 2, 3, 3], end = [3, 4, 5, 6], profit = [50, 10, 40, 70]
Output: 120
Explanation:
- Select jobs 1 and 4 (profits 50 + 70 = 120)
```

### **Example 2:**

```
Input: start = [1, 2, 3, 4, 6], end = [3, 5, 10, 6, 9], profit = [20, 20, 100, 70, 60]
Output: 150
Explanation:
- Select jobs 1, 4, and 5 → Total profit = 150
```

---

### **Constraints:**

* `1 <= n <= 10^4`
* `1 <= start[i] < end[i] <= 10^9`
* `1 <= profit[i] <= 10^4`

---

### **Hint / Approach:**

1. **Sort jobs by end time**.
2. **DP state:**

   ```
   dp[i] = max profit considering jobs[0..i]
   ```
3. **Recurrence:**

   ```
   dp[i] = max(dp[i-1], profit[i] + dp[lastNonConflict(i)])
   ```

   * `lastNonConflict(i)` = last job that ends before job[i] starts (use binary search)
4. Solve **iteratively** for O(n log n) or **top-down** with memoization.

---

✅ **Tip for Interviews:**

* Teaches **interval DP + greedy + binary search**.
* Variants include:

  * Weighted jobs with deadlines
  * Interval scheduling with multiple machines
  * Max weight independent set on interval graphs

---

I can also **write a ready-to-use C# DP skeleton** for `WeightedIntervalScheduling` using **binary search + DP**, ready for implementation.

Do you want me to do that?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Knapsack.Level2
{
    internal class MinimumSubsetSumDifference
    {
    }
}
/*
    Here’s a clear **problem statement** for your `MinimumSubsetSumDifference` class in **Dynamic Programming → Knapsack → Level 2**:

---

## **Problem Name:** Minimum Subset Sum Difference

### **Problem Statement:**

Given an array of **positive integers** `nums`, partition it into **two subsets** `S1` and `S2` such that the **absolute difference of their sums** is minimized:

[
\text{diff} = |sum(S1) - sum(S2)|
]

Return the **minimum possible difference**.

> This is a classic **subset sum / knapsack variant**.

---

### **Example 1:**

```
Input: nums = [1, 6, 11, 5]
Output: 1
Explanation:
- Partition: S1 = [1, 5, 6], S2 = [11]
- Sum(S1) = 12, Sum(S2) = 11, Difference = 1
```

### **Example 2:**

```
Input: nums = [1, 2, 3, 9]
Output: 3
Explanation:
- Partition: S1 = [1, 2, 3], S2 = [9]
- Difference = |6 - 9| = 3
```

---

### **Constraints:**

* `1 <= nums.length <= 100`
* `1 <= nums[i] <= 1000`

---

### **Hint / Approach:**

1. **Compute total sum** `total = sum(nums)`
2. Use **subset sum DP** to find **all achievable subset sums ≤ total/2**

   ```
   dp[i][s] = true if sum s can be formed using first i elements
   ```
3. Find the **largest s ≤ total/2** for which `dp[n][s] = true`
4. Minimum difference = `total - 2*s`

---

✅ **Tip for Interviews:**

* Teaches **subset sum DP + optimization for half-sum**.
* Variants include:

  * Partition equal subset sum
  * Count subsets with given difference
  * Multi-partition minimum difference

---

I can also **write a ready-to-use C# DP skeleton** for `MinimumSubsetSumDifference` using **2D or optimized 1D DP**.

Do you want me to do that?
 
*/
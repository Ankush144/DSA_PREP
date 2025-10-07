using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Knapsack.Level2
{
    internal class PartitionEqualSubsetSum
    {
    }
}
/*
    Here’s a clear **problem statement** for your `PartitionEqualSubsetSum` class in **Dynamic Programming → Knapsack → Level 2**:

---

## **Problem Name:** Partition Equal Subset Sum

### **Problem Statement:**

Given an array of **positive integers** `nums`, determine if it can be **partitioned into two subsets** such that the **sum of elements in both subsets is equal**.

* Return `true` if such a partition exists, otherwise `false`.

> This is a classic **subset sum / 0-1 knapsack variant**.

---

### **Example 1:**

```
Input: nums = [1, 5, 11, 5]
Output: true
Explanation:
- Partition: [1, 5, 5] and [11], both sums = 11
```

### **Example 2:**

```
Input: nums = [1, 2, 3, 5]
Output: false
Explanation:
- No way to partition into two equal-sum subsets
```

---

### **Constraints:**

* `1 <= nums.length <= 200`
* `1 <= nums[i] <= 100`

---

### **Hint / Approach:**

1. **Compute total sum** `total = sum(nums)`

   * If `total` is **odd**, return `false`
2. **Target sum** = `total / 2`
3. **Use subset sum DP** to check if a subset sums to `target`:

   ```
   dp[i][s] = true if sum s can be formed using first i elements
   ```
4. Optimize with **1D DP**:

   ```
   dp[s] |= dp[s - nums[i]]
   ```

---

✅ **Tip for Interviews:**

* Teaches **classic subset sum / 0-1 knapsack**
* Variants include:

  * Count number of partitions
  * Partition into K subsets
  * Minimum difference partition

---

I can also **write a ready-to-use C# DP skeleton** for `PartitionEqualSubsetSum` using **optimized 1D DP**.

Do you want me to do that?
 
*/
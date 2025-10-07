using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Knapsack.Level1
{
    internal class SubsetSum
    {
    }
}
/*
    Here’s a clear **problem statement** for your `SubsetSum` class in **Dynamic Programming → Knapsack → Level 1**:

---

## **Problem Name:** Subset Sum

### **Problem Statement:**

Given an array of **positive integers** `nums` and a **target sum `sum`**, determine if there exists a **subset of `nums` whose sum equals the target**.

* Return `true` if such a subset exists, otherwise `false`.

> This is a **classic 0/1 Knapsack variant** where each number can be chosen at most once.

---

### **Example 1:**

```
Input: nums = [3, 34, 4, 12, 5, 2], sum = 9
Output: true
Explanation:
- Subset [4, 5] sums to 9
```

### **Example 2:**

```
Input: nums = [1, 2, 3, 7], sum = 6
Output: true
Explanation:
- Subset [1, 2, 3] sums to 6
```

### **Example 3:**

```
Input: nums = [1, 2, 7], sum = 6
Output: false
```

---

### **Constraints:**

* `1 <= nums.length <= 100`
* `1 <= nums[i] <= 1000`
* `1 <= sum <= 10^4`

---

### **Hint / Approach:**

* Use **DP similar to 0/1 Knapsack**:

  ```
  dp[i][s] = true if subset of first i numbers can sum to s
  ```
* **Recurrence:**

  ```
  dp[i][s] = dp[i-1][s]  (exclude nums[i-1])
  dp[i][s] = dp[i-1][s-nums[i-1]] OR dp[i][s]  (include nums[i-1] if s >= nums[i-1])
  ```
* **Space optimization:** Use 1D DP array of size `sum+1`.

---

✅ **Tip for Interviews:**

* Teaches **basic 0/1 knapsack DP** in boolean form.
* Variants include:

  * Partition Equal Subset Sum
  * Target sum with +/- signs
  * Count of subsets with given sum

---

I can also **write a ready-to-use C# DP skeleton** for `SubsetSum` using **1D/2D DP**, ready for implementation.

Do you want me to do that?
 
*/
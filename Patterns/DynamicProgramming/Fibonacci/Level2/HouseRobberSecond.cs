using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Fibonacci.Level2
{
    internal class HouseRobberSecond
    {
    }
}
/*
    Here’s a clear **problem statement** for your `HouseRobberSecond` class in **Fibonacci / Level 2 DP**:

---

## **Problem Name:** House Robber II

### **Problem Statement:**

You are a robber planning to rob houses along a street arranged in a **circle**.

* Each house `i` has some amount of money `nums[i]`.
* **Adjacent houses cannot be robbed**, and because the street is circular, the **first and last houses are also adjacent**.
* Find the **maximum amount of money** you can rob without alerting the police.

---

### **Example 1:**

```
Input: nums = [2,3,2]
Output: 3
Explanation:
- Rob house 1 (0-based indexing)
- Cannot rob house 0 or 2 because they are adjacent to house 1
```

### **Example 2:**

```
Input: nums = [1,2,3,1]
Output: 4
Explanation:
- Rob house 1 and 3 → 2 + 2 = 4
```

---

### **Constraints:**

* `1 <= nums.length <= 100`
* `0 <= nums[i] <= 400`

---

### **Hint / Approach:**

* This is a **variation of the classic House Robber problem (Fibonacci DP)**.
* **Idea:** Break the circle:

  * Case 1: Rob houses **0 to n-2**
  * Case 2: Rob houses **1 to n-1**
  * Take the **max of the two cases**
* For each case, use the **standard linear House Robber DP**:

  ```
  dp[i] = max(dp[i-1], dp[i-2] + nums[i])
  ```

---

✅ **Tip for Interviews:**

* This teaches **adapting Fibonacci DP to circular constraints**.
* Variants:

  * Circular arrays with different adjacency rules
  * Robbing with cooldown periods

---

If you want, I can **write a ready-to-use C# DP solution skeleton** for `HouseRobberSecond`, using **O(1) space**, so you can implement and test immediately.

Do you want me to do that?
 
*/
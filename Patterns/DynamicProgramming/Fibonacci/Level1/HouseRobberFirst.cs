using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Fibonacci.Level1
{
    internal class HouseRobberFirst
    {
    }
}
/*
    Here’s a clear **problem statement** for your `HouseRobberFirst` class in **Fibonacci / Level 1 DP**:

---

## **Problem Name:** House Robber

### **Problem Statement:**

You are a robber planning to rob houses along a street.

* Each house `i` has some amount of money `nums[i]`.
* You **cannot rob two adjacent houses**.
* Find the **maximum amount of money** you can rob without alerting the police.

---

### **Example 1:**

```
Input: nums = [1,2,3,1]
Output: 4
Explanation: Rob houses 1 and 3 (1-based indexing) → 1 + 3 = 4
```

### **Example 2:**

```
Input: nums = [2,7,9,3,1]
Output: 12
Explanation: Rob houses 1, 3, 5 → 2 + 9 + 1 = 12
```

---

### **Constraints:**

* `1 <= nums.length <= 100`
* `0 <= nums[i] <= 400`

---

### **Hint / Approach:**

* This is a **classic DP / Fibonacci-like problem**.
* **Recurrence:**

  ```
  dp[i] = max(dp[i-1], dp[i-2] + nums[i])
  ```

  * `dp[i]` = max money robbing up to house i
* Can be implemented using:

  * **DP array**
  * **Space optimization:** Keep only last two values

---

✅ **Tip for Interviews:**

* This problem teaches **state definition and recurrence**.
* Variants:

  * House Robber II (circular houses)
  * Houses with constraints on distances

---

If you want, I can **write a ready-to-use C# DP solution skeleton** for `HouseRobberFirst`, optimized with **O(1) space**, so you can start coding immediately.

Do you want me to do that?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Interval.Level1
{
    internal class BurstBalloonsSimplerVersions
    {
    }
}
/*
    Here’s a clear **problem statement** for your `BurstBalloonsSimplerVersions` class in **Interval DP / Level 3**:

---

## **Problem Name:** Burst Balloons (Simpler Versions)

### **Problem Statement:**

You are given an array `nums` representing **balloons**, each with a positive integer value.

* When you **burst balloon `i`**, you earn `nums[i-1] * nums[i] * nums[i+1]` coins.

  * If `i-1` or `i+1` is out of bounds, treat it as `1`.
* After bursting, the balloon disappears, and the array shrinks.
* Your goal is to **maximize the total coins** collected by bursting all balloons.

> This is a **classic interval DP problem**, and simpler versions may have fewer balloons or fixed constraints.

---

### **Example 1:**

```
Input: nums = [3,1,5,8]
Output: 167
Explanation:
- One optimal order: Burst 1 → 5 → 3 → 8
- Total coins = 3*1*5 + 3*5*8 + ... = 167
```

### **Example 2 (Simpler Version):**

```
Input: nums = [1,2,3]
Output: 12
Explanation:
- Burst 2 → 1 → 3
- Coins = 1*2*3 + 1*1*3 + 1*1*1 = 12
```

---

### **Constraints (Simpler Version):**

* `1 <= nums.length <= 10`
* `1 <= nums[i] <= 100`

---

### **Hint / Approach:**

* Use **interval DP**:

  ```
  dp[left][right] = max coins from bursting all balloons in interval [left, right]
  ```
* Consider **which balloon to burst last** in the interval:

  ```
  dp[left][right] = max(dp[left][k-1] + nums[left-1]*nums[k]*nums[right+1] + dp[k+1][right]) for k in [left, right]
  ```
* Add **virtual balloons** with value 1 at both ends to simplify calculations.
* Solve recursively with **memoization** or iteratively.

---

✅ **Tip for Interviews:**

* Teaches **interval DP and thinking about subproblems in reverse order**.
* Simpler versions are useful for **building intuition** before tackling full-size `Burst Balloons`.

---

I can also **write a ready-to-use C# DP skeleton** for `BurstBalloonsSimplerVersions` with memoization and virtual padding for easy implementation.

Do you want me to do that?
 
*/
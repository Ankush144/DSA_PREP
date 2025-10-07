using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Fibonacci.Level1
{
    internal class ClimbingStairs
    {
    }
}
/*
        Here’s a **concrete problem statement** for your `ClimbingStairs` class in **Fibonacci / Level 1 DP**:

---

## **Problem Name:** Climbing Stairs

### **Problem Statement:**

You are climbing a staircase with `n` steps.

* You can take **either 1 or 2 steps** at a time.
* Find **how many distinct ways** you can reach the top of the staircase.

---

### **Example 1:**

```
Input: n = 3
Output: 3
Explanation:
- Ways to climb 3 steps:
  1. 1 + 1 + 1
  2. 1 + 2
  3. 2 + 1
```

### **Example 2:**

```
Input: n = 5
Output: 8
```

---

### **Constraints:**

* `1 <= n <= 45`

---

### **Hint / Approach:**

* This is a **classic Fibonacci DP problem**.
* **Recurrence:**

  ```
  dp[i] = dp[i-1] + dp[i-2]
  ```

  * `dp[i]` = number of ways to reach step `i`
  * Base cases: `dp[0] = 1`, `dp[1] = 1`
* Can be implemented using:

  * **Recursion + Memoization**
  * **Iterative DP (Bottom-up)**
  * **Fibonacci variables (space optimized)**

---

✅ **Tip for Interviews:**

* This problem teaches **state definition** and **recurrence relation**.
* Many advanced problems (e.g., K-step stairs, climbing with variable steps) are **extensions of this Fibonacci pattern**.

---

If you want, I can **also write a ready-to-use C# DP solution skeleton** for `ClimbingStairs` so you can start practicing immediately.

Do you want me to do that?

*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Fibonacci.Level2
{
    internal class TribonacciOrStaircaseVariants
    {
    }
}
/*
    Here’s a **concrete problem statement** for your `TribonacciOrStaircaseVariants` class in **Fibonacci / Level 2 DP**:

---

## **Problem Name:** Tribonacci / K-Step Staircase Variant

### **Problem Statement:**

You are climbing a staircase with `n` steps.

* You can take **1, 2, or 3 steps** at a time.
* Find **how many distinct ways** you can reach the top of the staircase.

> This is a **generalization of the classic Climbing Stairs problem**, also called **Tribonacci** because each step depends on the sum of the previous three steps.

---

### **Example 1:**

```
Input: n = 4
Output: 7
Explanation:
Ways to climb 4 steps:
1+1+1+1
1+1+2
1+2+1
2+1+1
2+2
1+3
3+1
```

### **Example 2:**

```
Input: n = 3
Output: 4
Explanation:
1+1+1
1+2
2+1
3
```

---

### **Constraints:**

* `1 <= n <= 37`

---

### **Hint / Approach:**

* This is a **Fibonacci-like DP problem generalized to 3 steps**.
* **Recurrence:**

  ```
  dp[i] = dp[i-1] + dp[i-2] + dp[i-3]
  ```

  * `dp[i]` = number of ways to reach step `i`
* Can be solved using:

  * **Recursion + Memoization**
  * **Iterative DP (Bottom-up)**
  * **Space optimization:** Keep only last three DP values

---

✅ **Tip for Interviews:**

* This problem teaches **generalizing Fibonacci DP to more steps / states**.
* Variants include:

  * K-step stairs
  * Steps with costs

---

If you want, I can **write a ready-to-use C# DP solution skeleton** for `TribonacciOrStaircaseVariants` so you can start practicing immediately.

Do you want me to do that?
 
*/
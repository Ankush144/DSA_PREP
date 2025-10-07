using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Interval.Level1
{
    internal class MCMOrMatrixChainMultiplicationBasic
    {
    }
}
/*
    Here’s a clear **problem statement** for your `MCMOrMatrixChainMultiplicationBasic` class in **Interval DP / Level 2–3**:

---

## **Problem Name:** Matrix Chain Multiplication (MCM) – Basic

### **Problem Statement:**

You are given an array `arr[]` of size `n` representing the **dimensions of `n-1` matrices**.

* The `i`-th matrix has dimensions `arr[i-1] x arr[i]`.
* Your task is to **determine the minimum number of scalar multiplications** needed to multiply all matrices in the most efficient order.

> This is a **classic interval DP problem**, often referred to as **Matrix Chain Multiplication (MCM)**.

---

### **Example 1:**

```
Input: arr = [1, 2, 3, 4]
Output: 18
Explanation:
- Matrices: A1(1x2), A2(2x3), A3(3x4)
- Optimal order: (A1*(A2*A3)) → Cost = 1*2*3 + 1*3*4 = 6 + 12 = 18
```

### **Example 2:**

```
Input: arr = [10, 30, 5, 60]
Output: 4500
Explanation:
- Matrices: A1(10x30), A2(30x5), A3(5x60)
- Optimal order: ((A1*A2)*A3) → Cost = 10*30*5 + 10*5*60 = 1500 + 3000 = 4500
```

---

### **Constraints:**

* `2 <= n <= 100`
* `1 <= arr[i] <= 500`

---

### **Hint / Approach:**

* Use **interval DP**:

  ```
  dp[i][j] = min cost to multiply matrices from i to j
  ```
* Consider **splitting at k**:

  ```
  dp[i][j] = min(dp[i][k] + dp[k+1][j] + arr[i-1]*arr[k]*arr[j]) for k in [i,j-1]
  ```
* Solve **bottom-up** or **top-down with memoization**.

---

✅ **Tip for Interviews:**

* Interval DP problem, teaches **thinking in subintervals**.
* Variants include:

  * Maximum cost
  * Parenthesization printing
  * Boolean parenthesization

---

I can also **write a ready-to-use C# DP solution skeleton** for `MCMOrMatrixChainMultiplicationBasic`, memoized and bottom-up.

Do you want me to do that?
 
*/
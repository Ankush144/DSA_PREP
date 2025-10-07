using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Fibonacci.Level2
{
    internal class UniquePaths
    {
    }
}
/*
    Here’s a clear **problem statement** for your `UniquePaths` class in **Fibonacci / Grid / Level 2 DP**:

---

## **Problem Name:** Unique Paths

### **Problem Statement:**

A robot is located at the **top-left corner** of an `m x n` grid (position `(0,0)`).

* The robot can **only move down or right** at any point in time.
* The robot is trying to reach the **bottom-right corner** `(m-1, n-1)`.
* Find **how many possible unique paths** the robot can take to reach the destination.

---

### **Example 1:**

```
Input: m = 3, n = 7
Output: 28
```

### **Example 2:**

```
Input: m = 3, n = 2
Output: 3
Explanation:
1. Right → Down → Down
2. Down → Down → Right
3. Down → Right → Down
```

---

### **Constraints:**

* `1 <= m, n <= 100`

---

### **Hint / Approach:**

* This is a **classic grid DP problem**.
* **Recurrence:**

  ```
  dp[i][j] = dp[i-1][j] + dp[i][j-1]
  ```

  * `dp[i][j]` = number of ways to reach cell `(i,j)`
* Base case:

  * `dp[0][0] = 1`
* Can be **space optimized** to a single array since only previous row is needed.

---

✅ **Tip for Interviews:**

* Teaches **grid DP and combinatorial counting**.
* Variants include:

  * Unique Paths with obstacles
  * Minimum path sum
  * Paths with restricted moves

---

If you want, I can **also write a ready-to-use C# DP solution skeleton** for `UniquePaths`, optimized with **O(n) space**, so you can implement and test immediately.

Do you want me to do that?
 
*/
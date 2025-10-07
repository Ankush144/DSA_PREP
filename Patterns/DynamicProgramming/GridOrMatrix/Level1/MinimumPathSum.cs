using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.GridOrMatrix.Level1
{
    internal class MinimumPathSum
    {
    }
}
/*
    Here’s a clear **problem statement** for your `MinimumPathSum` class in **Grid / Fibonacci-like DP / Level 2**:

---

## **Problem Name:** Minimum Path Sum

### **Problem Statement:**

Given an `m x n` grid filled with **non-negative numbers**, find a path from the **top-left corner** `(0,0)` to the **bottom-right corner** `(m-1,n-1)` which **minimizes the sum of all numbers along its path**.

* You can **only move down or right** at any point in time.

---

### **Example 1:**

```
Input: grid = [
  [1,3,1],
  [1,5,1],
  [4,2,1]
]
Output: 7
Explanation: Path 1→3→1→1→1 minimizes sum = 7
```

### **Example 2:**

```
Input: grid = [
  [1,2,3],
  [4,5,6]
]
Output: 12
```

---

### **Constraints:**

* `1 <= m, n <= 200`
* `0 <= grid[i][j] <= 100`

---

### **Hint / Approach:**

* This is a **classic 2D DP / grid problem**.
* **Recurrence:**

  ```
  dp[i][j] = grid[i][j] + min(dp[i-1][j], dp[i][j-1])
  ```

  * `dp[i][j]` = minimum path sum to reach cell `(i,j)`
* **Base case:**

  * `dp[0][0] = grid[0][0]`
* Can be **space optimized** to a single row or column since only previous row/column is needed.

---

✅ **Tip for Interviews:**

* Variants include:

  * Grid with obstacles
  * Maximum path sum
  * Diagonal movements allowed
  * Counting **number of minimum-sum paths**

---

If you want, I can **write a ready-to-use C# DP solution skeleton** for `MinimumPathSum`, optimized with **O(n) space**, ready to implement.

Do you want me to do that?
 
*/
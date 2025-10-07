using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.GridOrMatrix.Level1
{
    internal class UniquePaths
    {
    }
}
/*
    You already asked about `UniquePaths`, but here’s a **concise problem statement** for clarity in your **UniquePaths class**:

---

## **Problem Name:** Unique Paths

### **Problem Statement:**

A robot is at the **top-left corner** `(0,0)` of an `m x n` grid.

* The robot can only move **right** or **down**.
* Find the **total number of unique paths** to reach the **bottom-right corner** `(m-1, n-1)`.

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

* **2D DP:**

  ```
  dp[i][j] = dp[i-1][j] + dp[i][j-1]
  ```
* **Base case:** `dp[0][0] = 1`
* **Space optimization:** Use a single array representing the current row.

---

✅ **Tip for Interviews:**

* Teaches **grid DP and combinatorial counting**.
* Variants include:

  * Obstacles
  * Minimum path sum
  * Variable moves (e.g., diagonal allowed)

---

I can also **write a ready-to-use C# DP solution skeleton** for `UniquePaths` using **O(n) space** if you want.

Do you want me to do that?
 
*/
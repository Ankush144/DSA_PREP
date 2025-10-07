using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.GridOrMatrix.Level2
{
    internal class MaximumPathSumInGrid
    {
    }
}
/*
    Here’s a clear **problem statement** for your `MaximumPathSumInGrid` class in **Grid / DP / Level 2**:  

---

## **Problem Name:** Maximum Path Sum in Grid  

### **Problem Statement:**  
You are given an `m x n` grid filled with **integers** (can be positive, zero, or negative).  

- You need to find a path from the **top-left corner** `(0,0)` to the **bottom-right corner** `(m-1,n-1)`.  
- You can only **move down or right** at each step.  
- Return the **maximum sum of numbers** along the path.  

---

### **Example 1:**  
```
Input: grid = [
  [5,3,2],
  [1,9,1],
  [0,2,4]
]
Output: 21
Explanation:
Path: 5 → 3 → 9 → 2 → 4
Sum = 21
```

### **Example 2:**  
```
Input: grid = [
  [1,2,3],
  [4,5,6]
]
Output: 12
Explanation:
Path: 1 → 4 → 5 → 6
Sum = 12
```

---

### **Constraints:**  
- `1 <= m, n <= 200`  
- `-1000 <= grid[i][j] <= 1000`  

---

### **Hint / Approach:**  
- This is a **classic grid DP problem**.  
- **Recurrence:**  
  ```
  dp[i][j] = grid[i][j] + max(dp[i-1][j], dp[i][j-1])
  ```  
  - `dp[i][j]` = maximum path sum to reach cell `(i,j)`  
- Base case: `dp[0][0] = grid[0][0]`  
- Can be **space optimized** to a single row or column.  

---

✅ **Tip for Interviews:**  
- Variants include:  
  - Diagonal movements allowed  
  - Negative values / obstacles  
  - Maximum sum with exactly K steps  

---

If you want, I can **write a ready-to-use C# DP solution skeleton** for `MaximumPathSumInGrid`, optimized with **O(n) space**, ready to implement.  

Do you want me to do that?
*/
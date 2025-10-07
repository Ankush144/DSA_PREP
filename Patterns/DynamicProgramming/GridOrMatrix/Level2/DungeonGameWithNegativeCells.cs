using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.GridOrMatrix.Level2
{
    internal class DungeonGameWithNegativeCells
    {
    }
}
/*
    Here’s a clear **problem statement** for your `DungeonGameWithNegativeCells` class in **Grid / Advanced DP / Level 3**:  

---

## **Problem Name:** Dungeon Game  

### **Problem Statement:**  
You are given an `m x n` grid `dungeon` representing a dungeon:  

- Each cell `dungeon[i][j]` contains an integer:  
  - Negative = damage taken  
  - Zero = empty cell  
  - Positive = health gained  

- You start at the **top-left corner** `(0,0)` and need to reach the **bottom-right corner** `(m-1,n-1)` to rescue the princess.  
- You can only **move right or down** at each step.  
- You **cannot die**, i.e., your health must be **always ≥ 1**.  
- Find the **minimum initial health** required to reach the princess safely.  

---

### **Example 1:**  
```
Input: dungeon = [
  [-2,-3,3],
  [-5,-10,1],
  [10,30,-5]
]
Output: 7
Explanation:
- Path: (0,0)->(0,1)->(0,2)->(1,2)->(2,2)
- Minimum initial health = 7 to survive all negative cells
```

### **Example 2:**  
```
Input: dungeon = [[0]]
Output: 1
```

---

### **Constraints:**  
- `1 <= m, n <= 200`  
- `-1000 <= dungeon[i][j] <= 1000`  

---

### **Hint / Approach:**  
- This is a **reverse 2D DP problem**.  
- **DP state:**  
  ```
  dp[i][j] = min health needed to reach the princess from cell (i,j)
  ```  
- **Recurrence:**  
  ```
  dp[i][j] = max(1, min(dp[i+1][j], dp[i][j+1]) - dungeon[i][j])
  ```  
  - Ensure **health never drops below 1**  
- Solve **from bottom-right to top-left** (reverse traversal).  

---

✅ **Tip for Interviews:**  
- Teaches **grid DP with negative values and constraints**.  
- Variants:  
  - Multiple paths with obstacles  
  - 3D health / multiple players  

---

If you want, I can **write a ready-to-use C# DP solution skeleton** for `DungeonGameWithNegativeCells` using **bottom-up DP**, ready to implement.  

Do you want me to do that? 
*/
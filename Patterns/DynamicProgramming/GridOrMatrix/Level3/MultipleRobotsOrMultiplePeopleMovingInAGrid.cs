using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.GridOrMatrix.Level3
{
    internal class MultipleRobotsOrMultiplePeopleMovingInAGrid
    {
    }
}
/*
    Here’s a clear **problem statement** for your `MultipleRobotsOrMultiplePeopleMovingInAGrid` class in **Grid / Advanced DP / Level 3**:  

---

## **Problem Name:** Multiple Robots / Multiple People Moving in a Grid  

### **Problem Statement:**  
You are given an `m x n` grid with integers representing rewards or costs in each cell.  

- There are **two or more robots / people** starting from the **top-left corner `(0,0)`**.  
- All robots need to **reach the bottom-right corner `(m-1,n-1)`**, moving **only right or down**.  
- **Rules:**  
  1. Robots move simultaneously (or independently, but states are considered together).  
  2. If two robots occupy the same cell, the reward is counted **only once**.  
  3. Some cells may contain **obstacles (-1)** that cannot be entered.  

- Goal: Find the **maximum total reward** collected by all robots reaching the destination.  

> This is a **generalization of Cherry Pickup / Multiple Paths DP** problem.  

---

### **Example 1:**  
```
Input: grid = [
  [1, 1, 1],
  [0, 1, 0],
  [1, 1, 1]
]
Output: 7
Explanation:
- Robot1 path: (0,0)→(0,1)→(0,2)→(1,2)→(2,2)
- Robot2 path: (0,0)→(1,0)→(2,0)→(2,1)→(2,2)
- Collect rewards counting shared cells only once
```

### **Example 2:**  
```
Input: grid = [
  [1, -1],
  [2, 3]
]
Output: 5
```

---

### **Constraints:**  
- `1 <= m, n <= 50`  
- `grid[i][j]` can be `-1` (obstacle) or non-negative integers  
- Number of robots ≤ 2–3 (for practical DP)  

---

### **Hint / Approach:**  
- Use **multi-dimensional DP** to track positions of all robots:  
  ```
  dp[r1][c1][r2][c2] = max reward when
  robot1 at (r1,c1) and robot2 at (r2,c2)
  ```  
- Optimize by **state compression**: For 2 robots, c2 = r1 + c1 - r2 (like Cherry Pickup)  
- Use **memoization** to handle overlapping states  
- Time complexity: O(n^4) for 2 robots, careful optimization needed  

---

✅ **Tip for Interviews:**  
- Teaches **advanced grid DP with multiple agents**.  
- Variants:  
  - More than 2 robots  
  - Different start and end positions  
  - Obstacles, costs, or constraints on total steps  

---

I can also **write a ready-to-use C# DP solution skeleton** for `MultipleRobotsOrMultiplePeopleMovingInAGrid` using **3D/4D DP with memoization**, ready for implementation.  

Do you want me to do that? 
*/
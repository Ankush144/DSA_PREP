using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Knapsack.Level3
{
    internal class TargetSum
    {
    }
}
/*
    Here’s a clear **problem statement** for your `TargetSum` class in **Dynamic Programming → Knapsack → Level 3**:  

---

## **Problem Name:** Target Sum  

### **Problem Statement:**  
Given an array of **integers** `nums` and a **target sum** `S`, you need to **assign a `+` or `-` sign** to each number in the array such that the **sum of all numbers equals the target `S`**.  

- Return the **number of ways** to assign signs to reach the target sum.  

> This is a **classic DP + subset sum / 0-1 knapsack variant**.  

---

### **Example 1:**  
```
Input: nums = [1,1,1,1,1], S = 3
Output: 5
Explanation:
- Possible ways: 
  +1 +1 +1 -1 -1
  +1 +1 -1 +1 -1
  +1 -1 +1 +1 -1
  -1 +1 +1 +1 -1
  +1 +1 +1 +1 -1
```

### **Example 2:**  
```
Input: nums = [1,2,3], S = 0
Output: 2
Explanation:
- Possible ways: 
  +1 -2 +1
  -1 +2 -1
```

---

### **Constraints:**  
- `1 <= nums.length <= 20–30` (for brute force)  
- `0 <= nums[i] <= 1000`  
- `-1000 <= S <= 1000`  

---

### **Hint / Approach:**  
1. **Transform to subset sum problem:**  
   - Let `sum(nums) = total`  
   - Let `P` = sum of numbers with `+` sign  
   - Let `N` = sum of numbers with `-` sign  
   - Equation: `P - N = S` → `P = (S + total)/2`  
2. Count **subsets of nums** whose sum = `(S + total)/2`  
   - This becomes a **0/1 knapsack / subset sum problem**  
3. Use **DP to count subsets**:  
   ```
   dp[i][s] = number of ways to reach sum s using first i elements
   ```  

---

✅ **Tip for Interviews:**  
- Teaches **subset sum counting DP**  
- Variants include:  
  - Count subsets with given difference  
  - Assign signs for target sum  
  - Partition array with target constraints  

---

I can also **write a ready-to-use C# DP skeleton** for `TargetSum` using **1D or 2D DP**, ready for implementation.  

Do you want me to do that? 
*/
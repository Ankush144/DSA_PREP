using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Knapsack.Level2
{
    internal class CoinChangeFirst
    {
    }
}
/*
    Here’s a clear **problem statement** for your `CoinChangeFirst` class in **Dynamic Programming → Knapsack → Level 2**:  

---

## **Problem Name:** Coin Change – Minimum Coins  

### **Problem Statement:**  
Given an array of **coin denominations** `coins` and a **total amount** `amount`, determine the **minimum number of coins** required to make up the amount.  

- You can use **an unlimited number of each coin**.  
- Return `-1` if it is **impossible** to make the amount.  

---

### **Example 1:**  
```
Input: coins = [1, 2, 5], amount = 11
Output: 3
Explanation:
- 11 = 5 + 5 + 1 (3 coins)
```

### **Example 2:**  
```
Input: coins = [2], amount = 3
Output: -1
Explanation:
- Cannot make amount 3 with only 2-coin
```

---

### **Constraints:**  
- `1 <= coins.length <= 12`  
- `1 <= coins[i] <= 100`  
- `0 <= amount <= 10^4`  

---

### **Hint / Approach:**  
- Use **DP similar to unbounded knapsack**:  
  ```
  dp[i] = minimum coins needed for amount i
  ```  
- **Recurrence:**  
  ```
  dp[0] = 0
  dp[i] = min(dp[i], 1 + dp[i - coin]) for each coin <= i
  ```  
- Initialize `dp[i] = Infinity` for i > 0  
- **Bottom-up** or **top-down with memoization** works  

---

✅ **Tip for Interviews:**  
- Teaches **unbounded knapsack pattern**.  
- Variants include:  
  - Count total combinations to make amount  
  - Coin change with limited coins  
  - Minimum coins with extra constraints  

---

I can also **write a ready-to-use C# DP skeleton** for `CoinChangeFirst` using **1D DP** and memoization.  

Do you want me to do that? 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Interval.Level2
{
    internal class OptimalBST
    {
    }
}
/*
Here’s a clear **problem statement** for your `OptimalBST` class in **Interval DP / Level 3**:

---

## **Problem Name:** Optimal Binary Search Tree (OBST)

### **Problem Statement:**

You are given:

* `n` keys: `keys[1..n]` in **sorted order**
* `freq[1..n]` where `freq[i]` is the **search frequency** of `keys[i]`

Your task is to construct a **binary search tree (BST)** with these keys such that the **expected search cost is minimized**.

* **Cost of a node** = depth of node in BST × its frequency
* Return the **minimum total cost** of all searches.

> This is a **classic interval DP problem** and a fundamental DP + recursion example.

---

### **Example 1:**

```
Input: keys = [10, 12, 20], freq = [34, 8, 50]
Output: 142
Explanation:
- Optimal BST:
       20
      /
    10
      \
       12
- Total cost = 34*2 + 8*3 + 50*1 = 142
```

### **Example 2:**

```
Input: keys = [10, 12], freq = [5, 10]
Output: 20
```

---

### **Constraints:**

* `1 <= n <= 100`
* `1 <= freq[i] <= 1000`

---

### **Hint / Approach:**

* Use **interval DP**:

  ```
  dp[i][j] = minimum cost to construct BST with keys[i..j]
  ```
* **Recurrence:**

  ```
  dp[i][j] = min(
      dp[i][r-1] + dp[r+1][j] + sum(freq[i..j]) for r in [i..j]
  )
  ```

  * `r` is chosen as root of the subtree
* **Sum(freq[i..j])** accounts for depth increment of all nodes in the interval
* Solve **bottom-up** or **top-down with memoization**

---

✅ **Tip for Interviews:**

* Teaches **interval DP and choosing optimal root in subintervals**.
* Variants include:

  * Printing the actual BST
  * Variable search probabilities
  * OBST with dummy keys

---

I can also **write a ready-to-use C# DP skeleton** for `OptimalBST` using **interval DP with prefix sum optimization**, ready for practice.

Do you want me to do that?
 
*/
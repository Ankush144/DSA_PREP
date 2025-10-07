using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level3
{
    public class KnapsackProblem
    {
    }
}
/*
    Here’s a detailed **problem statement** for the **Knapsack Problem** using **Backtracking / Recursion**:

---

### **Problem: 0/1 Knapsack Problem**

**Problem Statement:**
Given:

* `n` items, each with a **weight** and a **value**
* A knapsack with maximum capacity `W`

Find the **maximum total value** of items that can be put into the knapsack such that:

* Each item is either **taken or not taken** (0/1),
* Total weight of selected items ≤ `W`.

You must solve this using **recursion / backtracking**.

---

### **Function Signature (C#):**

```csharp
int Knapsack(int[] weights, int[] values, int W, int n);
```

---

### **Input:**

* `weights` → array of integers representing weights of items
* `values` → array of integers representing values of items
* `W` → maximum weight capacity of the knapsack
* `n` → number of items

---

### **Output:**

* Maximum total value achievable without exceeding the knapsack capacity

---

### **Example 1:**

```
Input: weights = [1, 2, 3], values = [6, 10, 12], W = 5, n = 3
Output: 22
Explanation: Select items 2 and 3 (weight = 2+3=5, value = 10+12=22)
```

### **Example 2:**

```
Input: weights = [4, 5, 1], values = [1, 2, 3], W = 4, n = 3
Output: 3
Explanation: Only item 3 can fit (weight=1, value=3)
```

---

### **Hints / Approach (Backtracking / Recursion):**

1. **Recursive Template:**

   * For each item, you have **two choices**:

     1. **Include** the item (if weight ≤ remaining capacity)
     2. **Exclude** the item
   * Recursively compute maximum value for both choices and take the **maximum**.

2. **Base Case:**

   * If `n == 0` or `W == 0`, return 0 (no more items or no capacity left).

```text
Knapsack(weights, values, W, n):
    if n == 0 or W == 0: return 0
    if weights[n-1] > W: return Knapsack(weights, values, W, n-1)
    else: 
        include = values[n-1] + Knapsack(weights, values, W-weights[n-1], n-1)
        exclude = Knapsack(weights, values, W, n-1)
        return max(include, exclude)
```

3. **Optimizations:**

   * Use **memoization / DP** to speed up overlapping subproblems.

---

### **Why this is great for Backtracking / Recursion:**

* Classic **choice-based recursive problem**.
* Teaches **decision making at each step**: include or exclude.
* Foundation for **subset sum, combinatorial optimization, and dynamic programming**.

---

If you want, I can **write the full C# recursive + backtracking implementation for 0/1 Knapsack**, including a **memoized version for speed**.

Do you want me to do that?
 
*/
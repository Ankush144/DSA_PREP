using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level1
{
    public class FractionalKnapsack
    {
    }
}
/*
    Sure, Ankush! Here’s the **Fractional Knapsack problem** written like an interview-style problem statement.

---

## **Fractional Knapsack – Problem Statement**

**Problem:**

You are given **`n` items**, each with a **weight** `w[i]` and **value** `v[i]`.

You have a knapsack that can hold **maximum weight `W`**.

* Unlike the 0/1 Knapsack, here you can take **fractions of items**.
* The goal is to **maximize the total value** in the knapsack without exceeding the weight limit.

Return the **maximum value** you can carry.

---

### **Input Format**

* Integer `W` — maximum capacity of the knapsack
* Integer `n` — number of items
* Array `v[ ]` of length `n` — values of items
* Array `w[ ]` of length `n` — weights of items

---

### **Output Format**

* Return a **floating point number** — the **maximum value** that can be carried.

> Answer will be accepted if the absolute or relative error is less than `10^-2`.

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `1 ≤ W ≤ 10^9`
* `1 ≤ v[i], w[i] ≤ 10^9`

---

### **Example 1**

```
Input:
W = 50
v = [60, 100, 120]
w = [10, 20, 30]

Output:
240.0

Explanation:
- Take item 2 completely: weight 20, value 100
- Take item 3 completely: weight 30, value 120
- Total weight = 50, total value = 220
- Maximum value = 240 (take fractions to fill exactly if needed)
```

---

### **Example 2**

```
Input:
W = 10
v = [500]
w = [30]

Output:
166.67

Explanation:
- Only fraction of item can be taken: (10/30)*500 = 166.67
```

---

### **Greedy Idea / Hint**

1. Compute **value per unit weight** for each item: `v[i]/w[i]`
2. **Sort items** in decreasing order of value per weight
3. Pick items in this order:

   * If the whole item fits → take it
   * Else → take fraction to fill remaining capacity
4. Sum values → **maximum total value**

> Classic **Greedy + Sorting** pattern.

---

If you want, I can also **give the ready-to-use C# skeleton** for Fractional Knapsack, so you can practice implementing the greedy logic immediately.

Do you want me to do that?

 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level2
{
    public class CandyDistribution
    {
    }
}

/*
    Absolutely, Ankush! Here’s the **Candy Distribution problem** explained in a clean, interview-style problem statement.

---

## **Candy Distribution – Problem Statement**

**Problem:**

There are **`n` children standing in a line**, each with a rating value `ratings[i]`.

* You want to distribute **candies** to the children according to the following rules:

1. Each child must get **at least one candy**.
2. A child with a **higher rating than their neighbor** must get **more candies than that neighbor**.

Return the **minimum number of candies** you need to distribute to satisfy these rules.

---

### **Input Format**

* Integer `n` — number of children
* Array `ratings[ ]` of length `n` — rating values of the children

---

### **Output Format**

* Return an integer — **minimum candies** required

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `1 ≤ ratings[i] ≤ 10^5`

---

### **Example 1**

```
Input:
ratings = [1, 0, 2]

Output:
5

Explanation:
- Give candies as [2, 1, 2]
- Total = 2 + 1 + 2 = 5
```

---

### **Example 2**

```
Input:
ratings = [1, 2, 2]

Output:
4

Explanation:
- Give candies as [1, 2, 1]
- Total = 1 + 2 + 1 = 4
```

---

### **Hint / Greedy Idea**

1. **Left to right pass:**

   * If `ratings[i] > ratings[i-1]` → `candies[i] = candies[i-1] + 1`
   * Else → `candies[i] = 1`

2. **Right to left pass:**

   * If `ratings[i] > ratings[i+1]` → `candies[i] = max(candies[i], candies[i+1] + 1)`

3. **Sum all candies** → minimum required.

> Pattern: **Greedy + Two-pass / Left-right sweep**

---

If you want, I can also **give a ready-to-use C# skeleton for Candy Distribution**, so you can practice implementing the two-pass greedy logic efficiently.

Do you want me to create that?

 */

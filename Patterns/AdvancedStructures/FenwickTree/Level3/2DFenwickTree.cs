using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.FenwickTree.Level3
{
    internal class _2DFenwickTree
    {
    }
}

/*
    Here’s a full **interview-style problem statement** for your `_2DFenwickTree` class under
`Solve.Patterns.AdvancedStructures.FenwickTree.Level3` 👇

---

## 🧩 **Problem Name:** 2D Range Sum Queries using 2D Fenwick Tree (Binary Indexed Tree)

### **Problem Statement:**

You are given a **2D matrix** `matrix` of size `n × m`.
You need to design a data structure that efficiently supports:

1. **Update(row, col, val):** Update the element at `(row, col)` to `val`.
2. **SumRegion(row1, col1, row2, col2):** Return the sum of all elements inside the rectangle defined by the top-left corner `(row1, col1)` and bottom-right corner `(row2, col2)`.

> Solve this efficiently using a **2D Fenwick Tree (Binary Indexed Tree)** so that both updates and queries are `O(log n * log m)`.

---

### **Example 1:**

```text
Input:
matrix = [
  [3, 0, 1, 4, 2],
  [5, 6, 3, 2, 1],
  [1, 2, 0, 1, 5],
  [4, 1, 0, 1, 7],
  [1, 0, 3, 0, 5]
]

Operations:
SumRegion(2, 1, 4, 3) → 8
Update(3, 2, 2)           // matrix[3][2] = 2
SumRegion(2, 1, 4, 3) → 10
```

---

### **Constraints:**

* `1 <= n, m <= 1000`
* `-10^4 <= matrix[i][j] <= 10^4`
* Multiple updates and queries (up to 10^5)

---

### **Hint / Approach:**

1. **2D BIT Construction:**

   * Maintain `bit[i][j]` storing sum of the submatrix from `(1,1)` to `(i,j)`.
2. **Query SumRegion:**

   * Use inclusion-exclusion:

     ```
     sum(row1, col1, row2, col2) = sum(0,0,row2,col2) 
                                  - sum(0,0,row1-1,col2)
                                  - sum(0,0,row2,col1-1)
                                  + sum(0,0,row1-1,col1-1)
     ```
3. **Update(row, col, val):**

   * Update the BIT similar to 1D BIT, but propagate along both row and column dimensions.

**Time Complexity:**

* Build: O(n*m*log n*log m)
* Update: O(log n * log m)
* Query: O(log n * log m)

---

### ✅ **Variants / Bonus:**

* 2D **range updates + point query**
* **Maximum/minimum queries** in 2D submatrices
* Combine with **coordinate compression** for large indices

---

I can also provide a **ready-to-use C# skeleton** for `_2DFenwickTree` with `Update` and `SumRegion` methods if you want.

Do you want me to write that next?
     
*/
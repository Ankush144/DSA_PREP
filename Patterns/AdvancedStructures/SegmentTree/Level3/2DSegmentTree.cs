using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.SegmentTree.Level3
{
    internal class _2DSegmentTree
    {
    }
}
/*
     Here’s a clean **problem statement** for your `_2DSegmentTree` class under
`Solve.Patterns.AdvancedStructures.SegmentTree.Level3` 👇

---

## 🧩 **Problem Name:** 2D Segment Tree

### **Problem Statement:**

Given a 2D matrix `matrix` of integers, design a **2D Segment Tree** that can efficiently support:

1. **Update(row, col, val):** Update the element at position `(row, col)` to `val`.
2. **Query(row1, col1, row2, col2):** Return the **sum of elements** in the submatrix defined by the corners `(row1, col1)` and `(row2, col2)`.

> Efficiently compute **range sums in 2D** using a segment tree approach.

---

### **Example 1:**

```text
Input: matrix = [
  [3, 0, 1, 4, 2],
  [5, 6, 3, 2, 1],
  [1, 2, 0, 1, 5],
  [4, 1, 0, 1, 7],
  [1, 0, 3, 0, 5]
]
Operations:
Query(2,1,4,3) → 8
Update(3,2,2) → matrix[3][2] = 2
Query(2,1,4,3) → 10
```

---

### **Constraints:**

* `1 <= matrix.length, matrix[0].length <= 500`
* `-10^4 <= matrix[i][j] <= 10^4`
* Number of queries ≤ 10^4

---

### **Hint / Approach:**

1. Treat each row as a **1D Segment Tree**.
2. Build a **Segment Tree of Segment Trees**:

   * Outer tree manages rows.
   * Inner trees manage columns for each row segment.
3. For **query**: recursively combine results from relevant row segments, and within each, combine column results.
4. For **update**: update the leaf and propagate changes along both row and column trees.

**Time Complexity:** O(log n × log m) per query/update
**Space Complexity:** O(n × m)

---

### ✅ **Variants / Bonus:**

* 2D Segment Tree with **min/max queries**
* 2D Segment Tree with **range addition updates** using **lazy propagation**
* Solve problems like **maximum sum submatrix query with updates**

---

I can also provide a **ready-to-use C# skeleton** for a 2D Segment Tree if you want.

Do you want me to write that next?

*/
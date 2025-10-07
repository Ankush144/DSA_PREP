using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.BinarySearch.Level3
{
    public class FindPeakIn2DMatrix
    {
    }
}
/*Here’s a clear problem statement for **Find Peak in 2D Matrix** using a binary search–based approach:

---

### **Problem Statement: Find Peak in 2D Matrix**

**Description:**
Given a 2D integer matrix `mat` of size `m x n`, a **peak element** is an element that is **strictly greater than its neighbors** (top, bottom, left, and right).

Write a program to find **any peak element** in the matrix using a** binary search–based approach**.

* You may assume that elements outside the matrix are `-∞` (negative infinity).
* There may be multiple peaks; returning** any peak** is acceptable.

**Function Signature:**

```csharp
(int row, int col) FindPeakIn2DMatrix(int[][] mat)
```

**Input:**

* `mat`: A 2D integer array of size `m x n` (`1 <= m, n <= 500`).

**Output:**

*A tuple `(row, col)` representing the position of **any peak element** in the matrix.

**Example 1:**

```
Input: mat = [
  [10, 8, 10, 10],
  [14, 13, 12, 11],
  [15, 9, 11, 21],
  [16, 17, 19, 20]
]
Output: (2, 0) or(3, 3) or any other peak
Explanation: 
mat[2][0] = 15 is a peak (greater than neighbors 14, 9),
mat[3][3] = 20 is also a peak, etc.
```

**Constraints:**

* `1 <= m, n <= 500`
* `-10 ^ 9 <= mat[i][j] <= 10 ^ 9`
*Multiple peaks may exist. Return **any one**.

**Hint / Note:**

*Use * *binary search on columns or rows** to efficiently narrow down the peak.
* Find the global maximum in the middle column (or row) and decide whether to move left/right (or up/down) based on neighbors.
* The expected time complexity is **O(m log n)** if searching by columns, or **O(n log m)** if searching by rows.

---

If you want, I can also provide a **step-by-step C# implementation using binary search** to find a 2D peak.

Do you want me to do that?*/

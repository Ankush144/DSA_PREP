using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Solve.Patterns.ArrayAndString.PrefixSum.Level3
{
    public class TwoDPrefixSum
    {
    }
}
/*Here’s the problem statement for **2D Prefix Sum**:

---

### **Problem: 2D Prefix Sum (Range Sum Query 2D – Immutable)**

**Description:**
Given a 2D matrix `matrix` of integers, you need to **calculate the sum of elements inside a rectangle** defined by its upper-left and lower-right corners `(row1, col1)` and `(row2, col2)`.

Implement a class `NumMatrix` with the following methods:

1. * *Constructor:**

```text
NumMatrix(int[][] matrix)
```

*Initializes the object with the given 2D integer matrix.

2. **Query Method:**

```text
int SumRegion(int row1, int col1, int row2, int col2)
```

* Returns the sum of the elements of `matrix` inside the rectangle defined by `(row1, col1)` as the upper-left corner and `(row2, col2)` as the lower-right corner.

**Example:**

```text
Input:
matrix = [
  [3, 0, 1, 4, 2],
  [5, 6, 3, 2, 1],
  [1, 2, 0, 1, 5],
  [4, 1, 0, 1, 7],
  [1, 0, 3, 0, 5]
]
NumMatrix numMatrix = new NumMatrix(matrix);
numMatrix.SumRegion(2, 1, 4, 3); // Output: 8
numMatrix.SumRegion(1, 1, 2, 2); // Output: 11
numMatrix.SumRegion(1, 2, 2, 4); // Output: 12
```

**Constraints:**

* `m == matrix.length`
* `n == matrix[i].length`
* `1 <= m, n <= 200`
* `-10 ^ 5 <= matrix[i][j] <= 10 ^ 5`
* `0 <= row1 <= row2 < m`
* `0 <= col1 <= col2 < n`
*At most `10^4` calls will be made to `SumRegion`.

**Hint / Pattern:**

*Use * *2D prefix sums** to efficiently calculate the sum of any submatrix in O(1) time per query.

---

If you want, I can **also explain how the 2D prefix sum is computed and used** with a clear visual example. Do you want me to do that?
*/
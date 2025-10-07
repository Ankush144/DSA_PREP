using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Solve.Patterns.SortingAndSearching.BinarySearch.Level1
{
    public class SquareRootUsingBinarySearch
    {
    }
}
/*Here’s a clear problem statement for **Square Root using Binary Search**:

### **Problem Statement: Square Root using Binary Search**

**Description:**
Given a non-negative integer `x`, write a program to compute the **integer square root** of `x` using **binary search**.

* The integer square root of `x` is defined as the **largest integer `y` such that `y*y <= x`**.
* You must **not use the built-in square root functions**.
* Your solution should run in `O(log x)` time using **binary search**.

**Function Signature:**

```csharp
int SquareRoot(int x)
```

**Input:**

* `x`: A non-negative integer (`0 <= x <= 10^9`).

**Output:**

* An integer `y` which is the integer square root of `x`.

**Example 1:**

```
Input: x = 16
Output: 4
Explanation: 4 * 4 = 16
```

**Example 2:**

```
Input: x = 20
Output: 4
Explanation: 4 * 4 = 16 <= 20, but 5 * 5 = 25 > 20
```

**Example 3:**

```
Input: x = 0
Output: 0
```

**Constraints:**

* `0 <= x <= 10^9`
* Your solution should use **binary search** to find the integer square root efficiently.

**Note:**

* Think of the search space as `[0, x]` and narrow it down using the binary search approach.

---

If you want, I can also write a **step-by-step C# binary search approach for this problem**. Do you want me to do that?*/

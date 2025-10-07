using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.BinarySearch.Level2
{
    public class PeakElement
    {
    }
}
/*Here’s a precise problem statement for **Peak Element** using binary search:

---

### **Problem Statement: Peak Element**

**Description:**
A **peak element** in an array is an element that is **strictly greater than its neighbors**. Given an integer array `arr` of size `n`, find **any one peak element** and return its index.

* You may assume that `arr[-1] = arr[n] = -∞` (negative infinity), which means the first and last elements only have one neighbor.
* The array may contain multiple peaks; returning **any peak** is acceptable.
* Your solution must run in `O(log n)` time using **binary search**.

**Function Signature:**

```csharp
int FindPeakElement(int[] arr)
```

**Input:**

* `arr`: An integer array of size `n` (`1 <= n <= 10^5`).

**Output:**

* An integer representing the **index of any peak element**.

**Example 1:**

```
Input: arr = [1, 2, 3, 1]
Output: 2
Explanation: arr[2] = 3 is a peak element.
```

**Example 2:**

```
Input: arr = [1,2,1,3,5,6,4]
Output: 1 or 5
Explanation: arr[1] = 2 and arr[5] = 6 are both peak elements. Return any one.
```

**Constraints:**

* `1 <= n <= 10^5`
* `-10^9 <= arr[i] <= 10^9`

**Hint / Note:**

* Use **binary search on indices**.
* Compare the middle element with its neighbors to determine the direction to move.
* The algorithm should run in `O(log n)` time.

---

I can also provide a **step-by-step C# binary search implementation** for this problem if you want.

Do you want me to do that?
*/
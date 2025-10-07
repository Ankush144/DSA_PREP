using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Solve.Patterns.SortingAndSearching.BinarySearch.Level1
{
    public class StandardBinarySearch
    {
    }
}
/*Here’s a clear problem statement for **Standard Binary Search**:

---

### **Problem Statement: Standard Binary Search**

**Description:**
Given a** sorted array of integers** `arr` of size `n` and an integer `target`, write a program to find the **index of `target`** in the array using **binary search * *.

* If the target is not present in the array, return `-1`.
* Your solution must run in `O(log n)` time using **binary search * *.

* *Function Signature: **

```csharp
int BinarySearch(int[] arr, int target)
```

**Input:**

* `arr`: A sorted integer array of size `n` (sorted in non-decreasing order).
* `target`: An integer value to search in the array.

**Output:**

*An integer representing the **index of `target`** in `arr`, or `-1` if not found.

**Example 1:**

```
Input: arr = [1, 3, 5, 7, 9], target = 5
Output: 2
```

**Example 2:**

```
Input: arr = [2, 4, 6, 8, 10], target = 7
Output: -1
```

**Constraints:**

* `1 <= n <= 10 ^ 6`
* `-10 ^ 9 <= arr[i], target <= 10 ^ 9`
* `arr` is sorted in non-decreasing order.

**Note:**

*You * *cannot use linear search**.
* Standard binary search repeatedly divides the search interval in half until the target is found or the interval is empty.

---

If you want, I can also provide a **C# implementation of standard binary search** optimized for clarity and performance.
*/
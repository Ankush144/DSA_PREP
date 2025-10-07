using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Solve.Patterns.SortingAndSearching.BinarySearch.Level2
{
    public class SearchInRotatedSortedArray
    {
    }
}
/*Here’s a precise problem statement for **Search in Rotated Sorted Array** using binary search:

---

### **Problem Statement: Search in Rotated Sorted Array**

**Description:**
Given a** rotated sorted array** `arr` of size `n` and an integer `target`, write a program to find the **index of `target`** in the array using **binary search * *.

* The array was originally sorted in ascending order but was rotated at an unknown pivot.
* If the target is not present, return `-1`.
* Your solution must run in `O(log n)` time.

**Function Signature:**

```csharp
int SearchInRotatedArray(int[] arr, int target)
```

**Input:**

* `arr`: A rotated sorted array of size `n` containing **distinct integers** (`1 <= n <= 10^5`).
* `target`: An integer to search in the array (`-10^9 <= target <= 10^9`).

**Output:**

*An integer representing the **index of `target`** in `arr`, or `-1` if it does not exist.

**Example 1:**

```
Input: arr = [4, 5, 6, 7, 0, 1, 2], target = 0
Output: 4
```

**Example 2:**

```
Input: arr = [4, 5, 6, 7, 0, 1, 2], target = 3
Output: -1
```

**Example 3:**

```
Input: arr = [1], target = 0
Output: -1
```

**Constraints:**

* `1 <= n <= 10 ^ 5`
* `-10 ^ 9 <= arr[i], target <= 10 ^ 9`
*All elements of `arr` are **distinct**.

**Hint / Note:**

*Determine whether the target lies in the **rotated left half or right half** by comparing with the mid element and array boundaries.
* Modify standard binary search to handle rotation.

---

I can also provide a **C# binary search solution with step-by-step explanation** for this problem if you want.

Do you want me to do that?
*/
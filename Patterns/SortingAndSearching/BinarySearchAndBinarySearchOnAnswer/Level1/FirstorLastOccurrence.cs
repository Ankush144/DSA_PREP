using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.BinarySearch.Level1
{
    public class FirstorLastOccurrence
    {
    }
}
/*Here’s a precise problem statement for **First or Last Occurrence** using binary search:

---

### **Problem Statement: First or Last Occurrence**

**Description:**
Given a** sorted array of integers** (in non-decreasing order) `arr` of size `n` and an integer `target`, write a program to find the **first occurrence** and **last occurrence** of `target` in the array.

* If the target is not present in the array, return `-1` for that occurrence.
* Your solution **must use binary search** to achieve `O(log n)` time complexity.

**Function Signatures:**

```csharp
int FirstOccurrence(int[] arr, int target)
int LastOccurrence(int[] arr, int target)
```

**Input:**

* `arr`: A sorted integer array of size `n` (may contain duplicates).
* `target`: An integer to search for in the array.

**Output:**

* `FirstOccurrence`: Index of the first occurrence of `target` in `arr`.
* `LastOccurrence`: Index of the last occurrence of `target` in `arr`.

**Example 1:**

```
Input: arr = [1, 2, 2, 2, 3, 4, 5], target = 2
Output: FirstOccurrence = 1, LastOccurrence = 3
```

**Example 2:**

```
Input: arr = [1, 3, 5, 7], target = 4
Output: FirstOccurrence = -1, LastOccurrence = -1
```

**Constraints:**

* `1 <= n <= 10 ^ 6`
* `-10 ^ 9 <= arr[i], target <= 10 ^ 9`
* `arr` is sorted in non-decreasing order.

**Note:**

*Your solution should **not use linear search**.
* You may need to slightly modify the standard binary search to find the first and last occurrence separately.

---

If you want, I can also give a **step-by-step explanation of the binary search approach** for first and last occurrence with a C# implementation.

Do you want me to do that?
*/
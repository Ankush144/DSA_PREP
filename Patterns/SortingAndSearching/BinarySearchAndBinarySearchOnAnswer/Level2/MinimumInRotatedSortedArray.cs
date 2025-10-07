using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Solve.Patterns.SortingAndSearching.BinarySearch.Level2
{
    public class MinimumInRotatedSortedArray
    {
    }
}
/*Here’s a clear problem statement for **Minimum in Rotated Sorted Array** using binary search:

---

### **Problem Statement: Minimum in Rotated Sorted Array**

**Description:**
You are given a **rotated sorted array** `arr` of size `n` containing **distinct integers**. The array was originally sorted in **ascending order**, but then it was rotated at some unknown pivot.

Write a program to find the **minimum element** in the rotated sorted array using **binary search * *.

* *Function Signature: **

```csharp
int FindMin(int[] arr)
```

**Input:**

* `arr`: A rotated sorted array of size `n` with distinct integers (`1 <= n <= 10^5`).

**Output:**

*An integer representing the **minimum element** in the array.

**Example 1:**

```
Input: arr = [3, 4, 5, 1, 2]
Output: 1
```

**Example 2:**

```
Input: arr = [4, 5, 6, 7, 0, 1, 2]
Output: 0
```

**Example 3:**

```
Input: arr = [11, 13, 15, 17]
Output: 11
```

**Constraints:**

* `1 <= n <= 10 ^ 5`
* `-10 ^ 9 <= arr[i] <= 10 ^ 9`
*All elements of `arr` are **distinct**.

**Hint / Note:**

*The array is rotated at some unknown pivot.
* Use **binary search** to find the point of rotation, which corresponds to the **minimum element**.
* The solution should run in `O(log n)` time.

---

I can also provide a **C# binary search solution with step-by-step explanation** for finding the minimum if you want.

Do you want me to do that?
*/
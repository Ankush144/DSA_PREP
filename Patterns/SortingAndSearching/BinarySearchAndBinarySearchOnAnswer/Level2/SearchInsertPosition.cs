using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Solve.Patterns.SortingAndSearching.BinarySearch.Level2
{
    public class SearchInsertPosition
    {
    }
}
/*Here’s a clear problem statement for **Search Insert Position** using binary search:

---

### **Problem Statement: Search Insert Position**

**Description:**
Given a** sorted array of distinct integers** `arr` and a target integer `target`, write a program to find the **index where the target should be inserted** in the array to maintain the sorted order.

* If the target already exists in the array, return its index.
* If the target does not exist, return the index where it would be inserted.
* Your solution must run in `O(log n)` time using **binary search * *.

* *Function Signature: **

```csharp
int SearchInsertPosition(int[] arr, int target)
```

**Input:**

* `arr`: A sorted array of distinct integers of size `n` (`1 <= n <= 10^5`).
* `target`: An integer to search/insert in the array (`-10^9 <= target <= 10^9`).

**Output:**

*An integer representing the **index at which `target` is found or should be inserted**.

**Example 1:**

```
Input: arr = [1, 3, 5, 6], target = 5
Output: 2
Explanation: Target 5 is found at index 2.
```

**Example 2:**

```
Input: arr = [1, 3, 5, 6], target = 2
Output: 1
Explanation: Target 2 should be inserted at index 1.
```

**Example 3:**

```
Input: arr = [1, 3, 5, 6], target = 7
Output: 4
Explanation: Target 7 should be inserted at the end.
```

**Constraints:**

* `1 <= n <= 10 ^ 5`
* `-10 ^ 9 <= arr[i], target <= 10 ^ 9`
* `arr` is sorted in strictly increasing order.

**Hint / Note:**

*Use * *binary search** to find the **first element greater than or equal to `target`**.
* The insertion position corresponds to the index returned by this search.

---

I can also provide a **C# binary search implementation** for this problem if you want.

Do you want me to do that?*/

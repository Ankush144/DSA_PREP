using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.BinarySearch.Level3
{
    public class SplitArrayLargestSum
    {
    }
}
/*Here’s a clear problem statement for **Split Array Largest Sum** using binary search:

---

### **Problem Statement: Split Array Largest Sum**

**Description:**
Given an array `nums` of non-negative integers and an integer `m`, split the array into **exactly `m` non-empty continuous subarrays**.

* Write a program to **minimize the largest sum** among these `m` subarrays.
* Your solution should use **binary search on the possible sum**.

**Function Signature:**

```csharp
int SplitArray(int[] nums, int m)
```

**Input:**

* `nums`: An array of non-negative integers of size `n` (`1 <= n <= 10^5`).
* `m`: An integer representing the number of subarrays (`1 <= m <= n`).

**Output:**

*An integer representing the **minimum largest sum** among `m` subarrays.

**Example 1:**

```
Input: nums = [7, 2, 5, 10, 8], m = 2
Output: 18
Explanation:
Split as [7, 2, 5] and[10, 8], largest sum = 18
```

**Example 2:**

```
Input: nums = [1, 2, 3, 4, 5], m = 2
Output: 9
Explanation:
Split as [1, 2, 3, 4] and[5], largest sum = 9
```

**Constraints:**

* `1 <= n <= 10 ^ 5`
* `1 <= m <= n`
* `0 <= nums[i] <= 10 ^ 9`

**Hint / Note:**

*Use * *binary search on the answer**. The search range is `[max(nums), sum(nums)]`.
*For a candidate largest sum, check if it’s possible to split the array into ≤ `m` subarrays without exceeding the sum.
* Find the **minimum largest sum** that satisfies the condition.

---

I can also provide a **C# binary search implementation with explanation** for this problem if you want.

Do you want me to do that?
*/
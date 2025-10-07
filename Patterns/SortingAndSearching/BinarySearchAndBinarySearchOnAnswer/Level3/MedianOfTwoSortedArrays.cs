using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Solve.Patterns.SortingAndSearching.BinarySearch.Level3
{
    public class MedianOfTwoSortedArrays
    {
    }
}
/*Here’s a precise problem statement for **Median of Two Sorted Arrays**:

---

### **Problem Statement: Median of Two Sorted Arrays**

**Description:**
Given * *two sorted arrays** `nums1` and `nums2` of sizes `m` and `n`, respectively, write a program to find the **median of the two sorted arrays**.

* The overall run time complexity should be **O(log(min(m, n)))**, which implies using **binary search * *.
* The arrays may be of different sizes.

**Function Signature:**

```csharp
double FindMedianSortedArrays(int[] nums1, int[] nums2)
```

**Input:**

* `nums1`: A sorted integer array of size `m` (`0 <= m <= 10^5`).
* `nums2`: A sorted integer array of size `n` (`0 <= n <= 10^5`).

**Output:**

*A double representing the **median** of the combined sorted array.

**Example 1:**

```
Input: nums1 = [1, 3], nums2 = [2]
Output: 2.0
Explanation: The merged array is [1, 2, 3], median is 2.
```

**Example 2:**

```
Input: nums1 = [1, 2], nums2 = [3, 4]
Output: 2.5
Explanation: The merged array is [1, 2, 3, 4], median is (2 + 3) / 2 = 2.5
```

**Constraints:**

* `0 <= m, n <= 10 ^ 5`
* `-10 ^ 9 <= nums1[i], nums2[i] <= 10 ^ 9`
*At least one array is non-empty.

**Hint / Note:**

*Do * *not merge the arrays fully**, as it may be inefficient.
* Use **binary search on the smaller array** to partition arrays and find the correct median.
* The median is found when the **max of left partitions ≤ min of right partitions**.

---

I can also provide a **C# implementation using binary search on the smaller array** if you want.

Do you want me to do that?
*/
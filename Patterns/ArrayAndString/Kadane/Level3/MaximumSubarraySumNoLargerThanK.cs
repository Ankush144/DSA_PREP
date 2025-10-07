using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.Kadane.Level3
{
    public class MaximumSubarraySumNoLargerThanK
    {
    }
}
/*
## **Problem: Maximum Subarray Sum No Larger Than K**

**Description:**
Given an integer array `arr` and an integer `k`, find the **maximum sum of any contiguous subarray** of `arr` such that the sum is **less than or equal to `k`**.

A **subarray** is a contiguous part of the array.

**Input:**

* An integer array `arr` of length `n`
* An integer `k`

**Output:**

* An integer representing the **maximum subarray sum ≤ k**.

**Example 1:**

```
Input: arr = [1,2,3,4], k = 8
Output: 8
Explanation: Subarray [2,3,3] sums to 8 which is the maximum sum ≤ 8.
```

**Example 2:**

```
Input: arr = [2,2,-1,4], k = 3
Output: 3
Explanation: Subarray [2,1] or [2,-1,2] sums to 3 which is the max ≤ 3.
```

**Example 3:**

```
Input: arr = [5,6,7], k = 4
Output: 0
Explanation: No subarray sum ≤ 4 exists, return 0 (or could return negative infinity depending on definition).
```

**Constraints:**

* `1 <= arr.length <= 10^5`
* `-10^4 <= arr[i] <= 10^4`
* `-10^9 <= k <= 10^9`

**Hint / Pattern (Kadane-style approach):**

* Standard Kadane finds **maximum subarray sum** without restrictions.
* Here, we need to **skip subarrays whose sum exceeds `k`**, so a **modified Kadane with early stopping** or **prefix sums + binary search** approach is used:

  * Maintain **prefix sums** of the array.
  * For current prefix sum, check the **smallest prefix sum so far** such that `currentSum - prevSum <= k`.
  * Update the max sum accordingly.

---

If you want, I can also **draw a small example showing step-by-step Kadane + prefix sum approach** for `arr = [1,2,3]`, `k = 4` so it’s crystal clear.

Do you want me to do that?
*/
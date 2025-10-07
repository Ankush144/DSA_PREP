using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.Kadane.Level2
{
    public class MaximumProductSubarray
    {
    }
}
/*Here’s a clear problem statement for **Maximum Product Subarray** using Kadane’s idea:

---

## **Problem: Maximum Product Subarray**

**Description:**
Given an integer array `nums`, find the **contiguous subarray** (containing at least one number) that has the **largest product**, and return the product.

**Input:**

*An integer array `nums` of length `n`

**Output:**

*An integer representing the maximum product of any contiguous subarray.

**Example 1:**

```
Input: nums = [2, 3, -2, 4]
Output: 6
Explanation: The subarray[2, 3] has the largest product = 6.
```

**Example 2:**

```
Input: nums = [-2, 0, -1]
Output: 0
Explanation: The subarray[0] has the largest product = 0.
```

**Example 3:**

```
Input: nums = [-2, 3, -4]
Output: 24
Explanation: The subarray[3, -4] has the largest product = 24.
```

**Constraints:**

* `1 <= nums.length <= 10 ^ 5`
* `-10 <= nums[i] <= 10`

**Hint / Pattern:**

*Classic Kadane’s algorithm is used for **maximum sum subarrays**, but for **product**, you must track both **maximum and minimum products** at each step, because multiplying by a negative number can turn a small minimum into a large maximum.
* Keep two running values at each index:

  * `maxProd[i] = max(nums[i], nums[i] * maxProd[i - 1], nums[i] * minProd[i - 1])`
  * `minProd[i] = min(nums[i], nums[i] * maxProd[i - 1], nums[i] * minProd[i - 1])`

This allows handling negative numbers and zeros correctly while maintaining **Kadane-like linear time complexity**.

---

If you want, I can also give a **step-by-step example** showing how the `maxProd` and `minProd` arrays evolve for an input like `[-2,3,-4]` so it’s crystal clear.

Do you want me to do that?*/

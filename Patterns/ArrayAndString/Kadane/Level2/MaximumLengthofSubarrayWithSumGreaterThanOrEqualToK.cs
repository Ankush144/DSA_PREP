using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.Kadane.Level2
{
    public class MaximumLengthofSubarrayWithSumGreaterThanOrEqualToK
    {
    }
}
/*Here’s a clear problem statement for **Maximum Length of Subarray with Sum ≥ K** using Kadane’s idea:

---

## **Problem: Maximum Length of Subarray with Sum Greater Than or Equal to K**

**Description:**
Given an integer array `nums` and an integer `k`, find the length of the **longest contiguous subarray** whose sum is **greater than or equal to `k`**.

**Input:**

*An integer array `nums` of length `n`
* An integer `k`

**Output:**

*An integer representing the maximum length of any contiguous subarray with sum ≥ k.
* If no such subarray exists, return `0`.

**Example 1:**

```
Input: nums = [1, 2, 3, 4, 5], k = 11
Output: 3
Explanation: Subarray[3, 4, 5] has sum = 12 ≥ 11 and length = 3.
```

**Example 2:**

```
Input: nums = [-1, 2, 3, -2, 5], k = 4
Output: 4
Explanation: Subarray[2, 3, -2, 5] has sum = 8 ≥ 4 and length = 4.
```

**Example 3:**

```
Input: nums = [1, 1, 1, 1], k = 5
Output: 0
Explanation: No subarray has sum ≥ 5.
```

**Constraints:**

* `1 <= nums.length <= 10 ^ 5`
* `-10 ^ 4 <= nums[i] <= 10 ^ 4`
* `1 <= k <= 10 ^ 9`

**Hint / Pattern:**

*Kadane’s algorithm helps find **maximum sum subarrays**, but here you want **maximum length**.
* Maintain a running sum while tracking potential start indices. Use **prefix sums + deque** or **sliding window** techniques to efficiently find subarrays meeting the sum ≥ k constraint.

---

If you want, I can **explain step by step** how Kadane’s logic is adapted to find the **maximum length**, because it’s slightly different from the classic maximum sum problem.

Do you want me to do that?*/

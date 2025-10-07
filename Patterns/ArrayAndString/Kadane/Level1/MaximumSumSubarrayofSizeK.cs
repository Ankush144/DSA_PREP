using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.Kadane.Level1
{
    public class MaximumSumSubarrayofSizeK
    {
    }
}
/*Sure! Using** Kadane’s algorithm**, the problem can be stated as a **Maximum Subarray Sum** problem, but with a fixed size constraint if you adapt it slightly. Here’s the problem statement:

---

## **Problem: Maximum Sum Subarray of Size K (Kadane’s Approach)**

**Description:**
Given an integer array `nums` and an integer `k`, find the contiguous subarray of **size exactly `k`** that has the **maximum sum**. Return the sum of this subarray.

**Input:**

*An integer array `nums` of length `n`
* An integer `k` (1 ≤ k ≤ n)

**Output:**

*An integer representing the maximum sum of any contiguous subarray of size `k`.

**Example 1:**

```
Input: nums = [2, 1, 5, 1, 3, 2], k = 3
Output: 9
Explanation: Subarray[5, 1, 3] has the maximum sum = 9.
```

**Example 2:**

```
Input: nums = [2, 3, 4, 1, 5], k = 2
Output: 7
Explanation: Subarray[3, 4] has the maximum sum = 7.
```

**Constraints:**

* `1 <= nums.length <= 10 ^ 5`
* `-10 ^ 4 <= nums[i] <= 10 ^ 4`
* `1 <= k <= nums.length`

**Hint / Pattern:**

*Kadane’s algorithm is usually used to find the **maximum sum subarray of any size**, but here you can modify it by maintaining a running sum of the last `k` elements (sliding window style) while updating the maximum sum.
* This is a combination of **Sliding Window + Kadane’s insight**.

---

If you want, I can **draw a step-by-step example** showing how Kadane can be adapted for a subarray of **fixed size k**.

Do you want me to do that?*/

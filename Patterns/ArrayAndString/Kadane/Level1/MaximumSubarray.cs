using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.Kadane.Level1
{
    public class MaximumSubarray
    {
    }
}
/*Here’s a clean **problem statement** for **Maximum Subarray** using Kadane’s algorithm:

---

## **Problem: Maximum Subarray**

**Description:**
Given an integer array `nums`, find the **contiguous subarray** (containing at least one number) which has the **largest sum**, and return its sum.

**Input:**

*An integer array `nums` of length `n` (can contain negative numbers).

**Output:**

*An integer representing the maximum sum of a contiguous subarray.

**Example 1:**

```
Input: nums = [-2, 1, -3, 4, -1, 2, 1, -5, 4]
Output: 6
Explanation: [4, -1, 2, 1] has the largest sum = 6.
```

**Example 2:**

```
Input: nums = [1]
Output: 1
```

**Example 3:**

```
Input: nums = [5, 4, -1, 7, 8]
Output: 23
```

**Constraints:**

* `1 <= nums.length <= 10 ^ 5`
* `-10 ^ 4 <= nums[i] <= 10 ^ 4`

**Hint / Pattern:**

*Use * *Kadane’s Algorithm**: maintain a running sum, reset when it becomes negative, track maximum encountered sum.

---

If you want, I can also write a **step-by-step explanation of how Kadane works on Example 1** to make it crystal clear.

Do you want me to do that?
*/
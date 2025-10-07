using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Solve.Patterns.ArrayAndString.PrefixSum.Level2
{
    public class MinimumSizeSubarraySumGreaterThanOrEqualToTarget
    {
        public MinimumSizeSubarraySumGreaterThanOrEqualToTarget()
        {
                
        }
    }
}
/*Here’s a clear problem statement for **Minimum Size Subarray Sum ≥ Target**:

---

### **Problem: Minimum Size Subarray Sum Greater Than or Equal to Target**

**Description:**
Given an array of positive integers `nums` and a positive integer `target`, find the **minimal length of a contiguous subarray** of which the sum is **greater than or equal to `target`**. If no such subarray exists, return `0`.

**Return:**

*The length of the smallest contiguous subarray whose sum is ≥ `target`.

**Example 1:**

```text
Input: target = 7, nums = [2, 3, 1, 2, 4, 3]
Output: 2
Explanation: The subarray[4, 3] has the minimal length under the problem constraint.
```

**Example 2:**

```text
Input: target = 4, nums = [1, 4, 4]
Output: 1
Explanation: The subarray[4] has the minimal length.
```

**Example 3:**

```text
Input: target = 11, nums = [1, 2, 3, 4, 5]
Output: 3
Explanation: The subarray[3, 4, 5] sums to 12 which is ≥ 11 and has minimal length.
```

**Constraints:**

* `1 <= nums.length <= 10 ^ 5`
* `1 <= nums[i] <= 10 ^ 4`
* `1 <= target <= 10 ^ 9`

**Hint:**

*Can be solved efficiently using the** sliding window** technique.

---

If you want, I can also provide **a few edge cases** that are tricky for this problem. Do you want me to do that?*/

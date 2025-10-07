using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Solve.Patterns.ArrayAndString.PrefixSum.Level3
{
    public class LongestSubarrayWithSumK
    {
    }
}
/*Here’s a clear problem statement for **Longest Subarray With Sum K**:

---

### **Problem: Longest Subarray With Sum K**

**Description:**
Given an integer array `nums` and an integer `k`, find the **length of the longest contiguous subarray** whose elements sum up to exactly `k`.

**Return:**

*An integer representing the length of the longest subarray whose sum is `k`.

**Example 1:**

```text
Input: nums = [1, -1, 5, -2, 3], k = 3
Output: 4
Explanation: The subarray[1, -1, 5, -2] sums to 3.
```

**Example 2:**

```text
Input: nums = [-2, -1, 2, 1], k = 1
Output: 2
Explanation: The subarray[-1, 2] sums to 1.
```

**Constraints:**

* `1 <= nums.length <= 10 ^ 5`
* `-10 ^ 4 <= nums[i] <= 10 ^ 4`
* `-10 ^ 9 <= k <= 10 ^ 9`

**Hint / Pattern:**

*This problem is a * *prefix sum + hash map** pattern.
*Keep a running sum of elements and store the first index of each sum in a hash map.
* If `(current_sum - k)` exists in the map, you found a subarray summing to `k`.

---

I can also give a **step-by-step approach with examples** for this problem if you want—it’s a classic interview pattern. Do you want me to do that?
*/
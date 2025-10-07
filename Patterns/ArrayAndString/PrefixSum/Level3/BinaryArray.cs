using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Solve.Patterns.ArrayAndString.PrefixSum.Level3
{
    public class BinaryArray
    {
    }
}
/*Here’s a clear problem statement for **Binary Array / Max Consecutive Ones** (commonly asked in interviews):

---

### **Problem: Max Consecutive Ones in a Binary Array**

**Description:**
Given a **binary array** `nums` (i.e., an array consisting of only `0`s and `1`s), find the **maximum number of consecutive `1`s** in the array.

**Return:**

* An integer representing the length of the longest contiguous subarray containing only `1`s.

**Example 1:**

```text
Input: nums = [1,1,0,1,1,1]
Output: 3
Explanation: The longest consecutive 1s are [1,1,1].
```

**Example 2:**

```text
Input: nums = [1,0,1,1,0,1]
Output: 2
Explanation: The longest consecutive 1s are [1,1].
```

**Constraints:**

* `1 <= nums.length <= 10^5`
* `nums[i]` is either `0` or `1`.

**Hint / Pattern:**

* This is a **sliding window / prefix sum / counting** problem.
* You can maintain a running count of consecutive `1`s and update the maximum whenever a `0` is encountered.

---

If you want, I can also give **the advanced variant** where you’re allowed to **flip at most `k` zeros** to get the maximum consecutive ones. It’s a popular interview follow-up. Do you want me to explain that too?
Here’s a clear problem statement for **Binary Array / Max Consecutive Ones** (commonly asked in interviews):
*/

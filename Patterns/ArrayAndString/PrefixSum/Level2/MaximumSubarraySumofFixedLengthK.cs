using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Solve.Patterns.ArrayAndString.PrefixSum.Level2
{
    public class MaximumSubarraySumofFixedLengthK
    {
        public MaximumSubarraySumofFixedLengthK(int[] arr,int k)
        {
           //maximum sum of any contigous subarray of length k.

        }
    }
}
/*Here’s a clear problem statement for **Maximum Subarray Sum of Fixed Length K**:

---

### **Problem: Maximum Subarray Sum of Size K**

**Description:**
Given an array of integers `arr` and an integer `k`, find the **maximum sum of any contiguous subarray** of length `k`.

**Return:**

*The maximum sum possible for any subarray of size `k`.

**Example 1:**

```text
Input: arr = [2, 1, 5, 1, 3, 2], k = 3
Output: 9
Explanation: Subarray[5, 1, 3] has the maximum sum = 9
```

**Example 2:**

```text
Input: arr = [2, 3, 4, 1, 5], k = 2
Output: 7
Explanation: Subarray[3, 4] has the maximum sum = 7
```

**Constraints:**

* `1 <= arr.length <= 10 ^ 5`
* `-10 ^ 4 <= arr[i] <= 10 ^ 4`
* `1 <= k <= arr.length`

**Hint:**

*This problem can be efficiently solved using the** sliding window** technique.

---

If you want, I can also give a **list of similar sliding window problems** that are very popular in interviews.

Do you want me to do that?*/

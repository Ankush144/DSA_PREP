using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Solve.Patterns.ArrayAndString.PrefixSum.Level3
{
    public class MaximumSubarray
    {
        public MaximumSubarray(int[] arr)
        {
            Dictionary<int, int> map = new Dictionary<int, int>();

            var sum = 0;
            var maxsum = int.MinValue;
            for (int i=0;i<arr.Length;i++)
            {
                sum += arr[i];
                if (!map.ContainsKey(sum))
                {
                    map.Add(sum, 1);
                }
                else
                {
                    map[sum]++;
                }

                if (map[sum] > sum)
                {
                    maxsum = sum;
                }
                
            }
            Console.WriteLine(map);
        }
    }
}
/*Here’s the problem statement for **Maximum Subarray**:

---

### **Problem: Maximum Subarray**

**Description:**
Given an integer array `nums`, find the **contiguous subarray** (containing at least one number) which has the **largest sum** and return its sum.

**Return:**

*An integer representing the maximum sum of any contiguous subarray.

**Example 1:**

```text
Input: nums = [-2, 1, -3, 4, -1, 2, 1, -5, 4]
Output: 6
Explanation: The subarray[4, -1, 2, 1] has the largest sum 6.
```

**Example 2:**

```text
Input: nums = [1]
Output: 1
```

**Example 3:**

```text
Input: nums = [5, 4, -1, 7, 8]
Output: 23
```

**Constraints:**

* `1 <= nums.length <= 10 ^ 5`
* `-10 ^ 4 <= nums[i] <= 10 ^ 4`

**Hint / Pattern:**

*This is a * *prefix sum / Kadane’s algorithm** problem.
* Maintain a running sum and track the maximum sum so far.

---

If you want, I can also explain **step-by-step how prefix sum or Kadane’s algorithm solves this** in a clear, visual way. Do you want me to do that?*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.Deque.Level2
{
    internal class LongestSubarrayWithAbsoluteDiffLessThanOrEqualToLimit
    {
    }
}
/*
     
    Here’s a clear, interview-ready problem statement for **Longest Subarray with Absolute Diff ≤ Limit**:

---

## **Problem Name:** Longest Subarray with Absolute Diff Less Than or Equal to Limit

### **Problem Statement:**

Given an integer array `nums` and an integer `limit`, return the size of the **longest continuous subarray** such that the **absolute difference** between the **maximum** and **minimum** elements in the subarray is **less than or equal to `limit`**.

---

### **Example 1:**

```
Input: nums = [8,2,4,7], limit = 4
Output: 2
Explanation: The subarrays that satisfy the condition are:
[8,2] -> max-min = 6 > 4 (invalid)
[2,4] -> max-min = 2 <= 4 (valid)
[4,7] -> max-min = 3 <= 4 (valid)
So the longest length = 2.
```

### **Example 2:**

```
Input: nums = [10,1,2,4,7,2], limit = 5
Output: 4
Explanation: The subarray [2,4,7,2] has max = 7, min = 2, abs diff = 5, length = 4.
```

### **Example 3:**

```
Input: nums = [4,2,2,2,4,4,2,2], limit = 0
Output: 3
Explanation: The longest valid subarray is [2,2,2].
```

---

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `1 <= nums[i] <= 10^9`
* `0 <= limit <= 10^9`

---

### **Follow-up / Hint:**

* Solve in **O(n) time** using a **monotonic deque**:

  * Maintain one deque for **maximum values** and one for **minimum values**.
  * Keep expanding the window to the right; shrink from the left if **max - min > limit**.
  * Update the longest valid window length.

---

If you want, I can continue and give **all Deque/Monotonic Queue problem statements** in the same structured format, so you have a **complete ready-to-study sheet for deque problems**.

Do you want me to do that?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.MonotonicStack.Level3
{
    internal class SlidingWindowMaximum
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Sliding Window Maximum**:

---

## **Problem Name:** Sliding Window Maximum

### **Problem Statement:**

Given an integer array `nums` and an integer `k`, find the **maximum value** in every contiguous subarray (or sliding window) of size `k`.

* Return an array of **maximums for each window**.

---

### **Example 1:**

```
Input: nums = [1,3,-1,-3,5,3,6,7], k = 3
Output: [3,3,5,5,6,7]
Explanation:
- Window [1,3,-1] → max = 3
- Window [3,-1,-3] → max = 3
- Window [-1,-3,5] → max = 5
- Window [-3,5,3] → max = 5
- Window [5,3,6] → max = 6
- Window [3,6,7] → max = 7
```

### **Example 2:**

```
Input: nums = [1], k = 1
Output: [1]
```

---

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `-10^4 <= nums[i] <= 10^4`
* `1 <= k <= nums.length`

---

### **Follow-up / Hint:**

* Solve in **O(n) time** using a **deque (monotonic queue)**:

  1. Maintain a deque of **indices in decreasing order** of values.
  2. Remove indices **out of the current window**.
  3. Remove indices from the back if **current element ≥ elements at those indices**.
  4. The **front of the deque** is the maximum for the current window.

---

✅ **Tip for Interviews:**

* This is a **classic sliding window + monotonic deque problem**.
* Variants include **Minimum in Sliding Window**, **Sliding Window of Variable Size**, and **Max Sum/Min Sum in Sliding Window**.

---

If you want, I can **compile all Sliding Window / Deque / Monotonic Stack problems**, including **Max/Min Sliding Window variants, Longest Subarray with Limits, Shortest Subarray Sum ≥ K**, into a **single ready-to-practice roadmap** for interviews.

Do you want me to do that?
 
*/
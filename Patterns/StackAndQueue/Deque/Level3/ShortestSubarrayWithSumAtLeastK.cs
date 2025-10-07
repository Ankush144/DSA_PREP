using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.Deque.Level3
{
    internal class ShortestSubarrayWithSumAtLeastK
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Shortest Subarray with Sum at Least K**:

---

## **Problem Name:** Shortest Subarray with Sum at Least K

### **Problem Statement:**

Given an integer array `nums` and an integer `k`, find the **length of the shortest, contiguous subarray** such that the **sum of its elements is at least `k`**.

* If there is **no such subarray**, return `-1`.
* The array may contain **negative numbers**, so standard sliding window may not work.

---

### **Example 1:**

```
Input: nums = [1,2,3,4,5], k = 11
Output: 3
Explanation: The subarray [3,4,5] has sum 12 ≥ 11.
```

### **Example 2:**

```
Input: nums = [1, -1, 5, -2, 3], k = 3
Output: 1
Explanation: The subarray [5] has sum 5 ≥ 3.
```

### **Example 3:**

```
Input: nums = [2, -1, 2], k = 3
Output: 3
Explanation: The whole array [2, -1, 2] has sum 3 ≥ 3.
```

---

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `-10^5 <= nums[i] <= 10^5`
* `1 <= k <= 10^9`

---

### **Follow-up / Hint:**

* Solve in **O(n) time** using a **monotonic deque**:

  1. Compute **prefix sums** of the array.
  2. Maintain a deque of indices such that the **prefix sums are increasing**.
  3. For each prefix sum, remove indices from the front if **current sum − deque front ≥ k** (update minimum length).
  4. Remove indices from the back if **current prefix sum ≤ last in deque** to maintain monotonicity.

---

✅ **Tip for Interviews:**

* This is a **hard variant of monotonic queue/sliding window problems**.
* Understanding **prefix sums + deque** is key.

---

If you want, I can **compile all Deque / Monotonic Queue problems** (Level 1 / 2 / 3) into a **single ready-to-practice roadmap with problem statements and links**, so you have a **complete sheet for deque interviews**.

Do you want me to do that?
 
*/
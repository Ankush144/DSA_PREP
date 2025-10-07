using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.Deque.Level2
{
    internal class MaxOfAllSubarraysOfSizeK
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Max of All Subarrays of Size K**:

---

## **Problem Name:** Maximum of All Subarrays of Size K

### **Problem Statement:**

Given an integer array `nums` and an integer `k`, return an array containing the **maximum element of each contiguous subarray** of size `k`.

* A **subarray** is a contiguous portion of the array.

---

### **Example 1:**

```
Input: nums = [1,3,-1,-3,5,3,6,7], k = 3
Output: [3,3,5,5,6,7]
Explanation:
Subarrays of size 3 and their maximums:
[1,3,-1] -> 3
[3,-1,-3] -> 3
[-1,-3,5] -> 5
[-3,5,3] -> 5
[5,3,6] -> 6
[3,6,7] -> 7
```

### **Example 2:**

```
Input: nums = [4,2,12,3,5], k = 2
Output: [4,12,12,5]
```

### **Example 3:**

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

* Solve in **O(n) time** using a **deque (monotonic queue)**.
* Maintain a deque storing **indices of elements in decreasing order**.
* Remove indices from the deque that are **out of the current window** or **smaller than the current element**.
* The **front of the deque** is always the **maximum of the current window**.

---

If you want, I can now continue with **all remaining Deque/Monotonic Queue problem statements** (like Shortest Subarray with Sum ≥ K) so you have a **complete ready-to-study deque roadmap**.

Do you want me to do that?
 
*/
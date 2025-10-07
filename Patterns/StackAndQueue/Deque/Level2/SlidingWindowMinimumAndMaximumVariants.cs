using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.Deque.Level2
{
    internal class SlidingWindowMinimumAndMaximumVariants
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Sliding Window Minimum and Maximum Variants**:

---

## **Problem Name:** Sliding Window Minimum / Maximum Variants

### **Problem Statement:**

Given an integer array `nums` and an integer `k`, find **both the minimum and maximum elements** in every contiguous **subarray of size `k`**.

* Return two arrays: one containing **maximums** and one containing **minimums** for each sliding window.

* Variants may include:

  * Sliding window with additional constraints (e.g., only consider elements ≤ limit).
  * Sliding window of variable size (dynamic k).
  * Longest/shortest subarray problems using min/max in a window.

---

### **Example 1:**

```
Input: nums = [1,3,-1,-3,5,3,6,7], k = 3
Output: 
Max array: [3,3,5,5,6,7]
Min array: [-1,-3,-3,-3,3,3]
Explanation: 
Each window of size 3 gives its maximum and minimum.
```

### **Example 2:**

```
Input: nums = [4,2,12,3,5], k = 2
Output:
Max array: [4,12,12,5]
Min array: [2,2,3,3]
```

---

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `-10^9 <= nums[i] <= 10^9`
* `1 <= k <= nums.length`

---

### **Follow-up / Hint:**

* Solve in **O(n) time** using **two deques**:

  1. One deque to maintain **maximum values**.
  2. One deque to maintain **minimum values**.
* Slide the window to the right, removing indices **out of range** or elements **smaller/larger than current** to maintain monotonicity.

---

If you want, I can continue and give **remaining hard-level deque problems** like **Shortest Subarray with Sum ≥ K** in the same structured format, so you’ll have a **complete ready-to-study sheet for deque problems**.

Do you want me to do that?
 
*/
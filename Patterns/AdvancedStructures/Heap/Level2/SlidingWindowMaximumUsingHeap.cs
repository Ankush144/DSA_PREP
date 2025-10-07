using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Heap.Level2
{
    internal class SlidingWindowMaximumUsingHeap
    {
    }
}
/*
    Here’s a clean **problem statement** for your `SlidingWindowMaximumUsingHeap` class under
`Solve.Patterns.AdvancedStructures.Heap.Level2` 👇

---

## 🧩 **Problem Name:** Sliding Window Maximum (Heap Version)

### **Problem Statement:**

Given an integer array `nums` and an integer `k`, return an array representing the **maximum value of each sliding window of size k**.

> Solve this using a **Heap / Priority Queue**.

---

### **Example 1:**

```text
Input: nums = [1,3,-1,-3,5,3,6,7], k = 3
Output: [3,3,5,5,6,7]
Explanation:
Window positions and their max:
[1 3 -1] → 3
[3 -1 -3] → 3
[-1 -3 5] → 5
[-3 5 3] → 5
[5 3 6] → 6
[3 6 7] → 7
```

### **Example 2:**

```text
Input: nums = [1], k = 1
Output: [1]
```

---

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `1 <= k <= nums.length`
* `-10^4 <= nums[i] <= 10^4`

---

### **Hint / Approach:**

1. Use a **max-heap** that stores `(num, index)` pairs to track current window maximum.
2. For each new element:

   * Push it into the heap.
   * Pop elements from the heap **if they are outside the current window** (`index < i - k + 1`).
3. The **top of the heap** after processing each window is the maximum.

**Time Complexity:** O(n log k)
**Space Complexity:** O(k)

---

### ✅ **Variants / Bonus:**

* Sliding window **minimum** using min-heap
* **Monotonic deque** version for O(n) time
* Maximum of every **subarray of size k** in a **stream**

---

I can also provide a **C# skeleton class** using `PriorityQueue<(int num,int index), int>` to implement this if you want.

Do you want me to do that next?
     
*/

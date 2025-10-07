using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.Deque.Level3
{
    internal class MaxSlidingWindowVariants
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Max Sliding Window Variants**:  

---

## **Problem Name:** Max Sliding Window Variants  

### **Problem Statement:**  
Given an integer array `nums` and an integer `k`, find the **maximum element** in every sliding window of size `k`.  

- **Variants** include:  
  1. Sliding window of variable size.  
  2. Sliding window with constraints on elements (e.g., only positive numbers, or elements ≤ limit).  
  3. Combining sliding window max with other operations, like sum or count.  

- Return an array of the **maximums for each window**.  

---

### **Example 1:**  
```
Input: nums = [1,3,-1,-3,5,3,6,7], k = 3
Output: [3,3,5,5,6,7]
Explanation: Maximum of each window of size 3.
```

### **Example 2 (Variant):**  
```
Input: nums = [4,2,12,3,5], k = 2
Constraint: Only consider elements <= 10
Output: [4,2,3,5]
Explanation: Maximum in each window while ignoring elements > 10.
```

---

### **Constraints:**  
- `1 <= nums.length <= 10^5`  
- `-10^9 <= nums[i] <= 10^9`  
- `1 <= k <= nums.length`  

---

### **Follow-up / Hint:**  
- Solve in **O(n) time** using a **deque (monotonic queue)**.  
- Maintain a deque storing **indices of elements in decreasing order**.  
- Remove indices **out of the current window** or elements **smaller than current** to maintain monotonicity.  
- The **front of the deque** is always the **maximum of the current window**.  

---

If you want, I can now give the **last hard-level deque problem** (**Shortest Subarray with Sum ≥ K**) in the same structured format, so you’ll have a **complete deque roadmap** for interview prep.  

Do you want me to do that? 
*/
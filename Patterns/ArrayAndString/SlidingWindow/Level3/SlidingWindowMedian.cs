using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level3
{
    internal class SlidingWindowMedian
    {
    }
}
/*
    Here’s a clear **problem statement** for your `SlidingWindowMedian` class in **Arrays & Strings → Sliding Window → Level 3**:  

---

## **Problem Name:** Sliding Window Median  

### **Problem Statement:**  
Given an integer array `nums` and an integer `k`, there is a **sliding window of size `k`** which moves from the left of the array to the right by one position at a time.  

- You need to **return an array of the medians** of each window.  
- The **median** is:  
  - The middle element of the sorted window if `k` is odd  
  - The average of the two middle elements if `k` is even  

---

### **Example 1:**  
```
Input: nums = [1,3,-1,-3,5,3,6,7], k = 3
Output: [1,-1,-1,3,5,6]
Explanation:
Window positions and medians:
[1,3,-1] -> 1
[3,-1,-3] -> -1
[-1,-3,5] -> -1
[-3,5,3] -> 3
[5,3,6] -> 5
[3,6,7] -> 6
```

### **Example 2:**  
```
Input: nums = [1,2], k = 1
Output: [1,2]
```

---

### **Constraints:**  
- `1 <= k <= nums.length <= 10^5`  
- `nums[i]` can be any integer  

---

### **Hint / Approach:**  
1. Use **two heaps (max heap + min heap)** to maintain the sliding window:  
   - Max heap for the smaller half  
   - Min heap for the larger half  
2. When the window slides:  
   - Remove the outgoing element  
   - Add the incoming element  
   - Rebalance the heaps  
3. The **median** is:  
   - Top of max heap if odd  
   - Average of tops of max heap and min heap if even  

- **Time Complexity:** O(n log k)  
- **Space Complexity:** O(k)  

---

✅ **Tip for Interviews:**  
- Classic **heap + sliding window problem**  
- Variants include:  
  - Sliding window max/min (monotonic deque)  
  - Median of data stream  
  - Kth largest in a window  

---

I can also **write a ready-to-use C# skeleton using two heaps** for `SlidingWindowMedian`, fully implemented for practice.  

Do you want me to do that? 
*/
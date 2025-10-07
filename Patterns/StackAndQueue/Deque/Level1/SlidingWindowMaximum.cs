using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.Deque.Level1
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
Given an integer array `nums` and an integer `k`, there is a **sliding window of size `k`** which moves from the **left** to the **right** of the array, one position at a time.  

Return an array of the **maximum values** in each sliding window.  

---

### **Example 1:**  
```
Input: nums = [1,3,-1,-3,5,3,6,7], k = 3
Output: [3,3,5,5,6,7]
Explanation:
Window positions and maximums:
[1 3 -1] -3 5 3 6 7 -> 3
1 [3 -1 -3] 5 3 6 7 -> 3
1 3 [-1 -3 5] 3 6 7 -> 5
1 3 -1 [-3 5 3] 6 7 -> 5
1 3 -1 -3 [5 3 6] 7 -> 6
1 3 -1 -3 5 [3 6 7] -> 7
```

### **Example 2:**  
```
Input: nums = [1], k = 1
Output: [1]
```

---

### **Constraints:**  
- `1 <= nums.length <= 10^5`  
- `-10^4 <= nums[i] <= 10^4`  
- `1 <= k <= nums.length`  

---

### **Follow-up / Hint:**  
- Solve it in **O(n) time** using a **deque (monotonic queue)**.  
- Maintain a deque that stores indices of elements in **decreasing order**.  
- The front of the deque is the **maximum of the current window**.  
- Remove indices from the deque which are **out of the window** or **smaller than the current element**.  

---

If you want, I can continue and give **all Deque/Monotonic Queue problem statements** in the same structured format, so you have a **complete ready-to-study sheet for deque problems**.  

Do you want me to do that? 
*/
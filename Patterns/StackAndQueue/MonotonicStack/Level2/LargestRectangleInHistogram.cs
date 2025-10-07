using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.MonotonicStack.Level2
{
    internal class LargestRectangleInHistogram
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Largest Rectangle in Histogram**:

---

## **Problem Name:** Largest Rectangle in Histogram

### **Problem Statement:**

Given an array of integers `heights` representing the **heights of bars in a histogram** (all bars have width `1`), find the **area of the largest rectangle** that can be formed in the histogram.

---

### **Example 1:**

```
Input: heights = [2,1,5,6,2,3]
Output: 10
Explanation: 
The largest rectangle has height 5 and 6 (width 2) → area = 5*2 = 10
```

### **Example 2:**

```
Input: heights = [2,4]
Output: 4
Explanation: 
The largest rectangle has height 4 and width 1 → area = 4
```

---

### **Constraints:**

* `1 <= heights.length <= 10^5`
* `0 <= heights[i] <= 10^4`

---

### **Follow-up / Hint:**

* Solve in **O(n) time** using a **monotonic stack**:

  1. Maintain a stack of **indices of increasing bar heights**.
  2. When the current height is **less than the top of the stack**, pop indices and calculate area:

     * **Height** = height at popped index
     * **Width** = current index − index of previous element in stack − 1
  3. Push current index onto the stack.
  4. Repeat for all bars and finally pop remaining bars from the stack to calculate areas.

---

✅ **Tip for Interviews:**

* This is a **classic monotonic stack problem**.
* Understanding **how to compute width using stack indices** is key.
* Variants include **Maximal Rectangle in a 2D matrix**.

---

If you want, I can continue with **Trapping Rain Water** and the remaining **Monotonic Stack / Deque problems** to complete your **full roadmap**.

Do you want me to do that?
    
*/
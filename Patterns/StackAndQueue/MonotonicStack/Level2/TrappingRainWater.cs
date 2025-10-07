using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.MonotonicStack.Level2
{
    internal class TrappingRainWater
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Trapping Rain Water**:

---

## **Problem Name:** Trapping Rain Water

### **Problem Statement:**

Given an array of non-negative integers `height` representing an **elevation map** where the width of each bar is 1, compute **how much water it can trap after raining**.

* Each element represents the **height of a bar**.
* Water trapped at position `i` = `min(maxLeft, maxRight) - height[i]`

---

### **Example 1:**

```
Input: height = [0,1,0,2,1,0,1,3,2,1,2,1]
Output: 6
Explanation: 
Water trapped at positions: 1→0, 2→1, 3→0, 4→1, 5→2, 6→1, 7→0, 8→0, 9→1, 10→0, 11→0
Total water = 6
```

### **Example 2:**

```
Input: height = [4,2,0,3,2,5]
Output: 9
```

---

### **Constraints:**

* `1 <= height.length <= 2 * 10^4`
* `0 <= height[i] <= 10^5`

---

### **Follow-up / Hint:**

**Multiple approaches:**

1. **Brute Force (O(n^2))**:

   * For each position, find the max to its left and right, then calculate trapped water.

2. **Prefix & Suffix Max Arrays (O(n))**:

   * Precompute `maxLeft[i]` and `maxRight[i]`, then calculate water at each position.

3. **Two-Pointer / Monotonic Stack (O(n))**:

   * Two-pointer: keep track of `leftMax` and `rightMax`, move pointers inward.
   * Stack: maintain indices of bars; pop when current height > top of stack and calculate trapped water.

---

✅ **Tip for Interviews:**

* This is a **classic water-trapping problem** and often asked in **arrays + stacks category**.
* Be comfortable with **two-pointer** and **monotonic stack** approaches.

---

If you want, I can now **compile all Monotonic Stack & Deque problems** (Next Greater Element, Daily Temperatures, Sliding Window, Trapping Rain Water, Largest Rectangle, Max/Min Sliding Window) into a **complete ready-to-practice roadmap**, level-wise, for interviews.

Do you want me to do that?
    
*/
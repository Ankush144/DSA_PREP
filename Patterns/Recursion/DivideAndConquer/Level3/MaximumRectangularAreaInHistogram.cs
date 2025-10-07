using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.DivideAndConquer.Level3
{
    internal class MaximumRectangularAreaInHistogram
    {
    }
}
/*
    Here’s a detailed **problem statement** for **Maximum Rectangular Area in Histogram** using **Divide and Conquer**:

---

### **Problem: Maximum Rectangular Area in Histogram (Divide & Conquer)**

**Problem Statement:**
Given an array of `n` non-negative integers representing the heights of bars in a histogram (all bars have width 1), find the area of the **largest rectangle** that can be formed under the histogram.

You must solve this using a **divide and conquer approach**.

---

### **Function Signature (C#):**

```csharp
int MaxHistogramArea(int[] heights, int start, int end)
```

---

### **Input:**

* `heights` → array of non-negative integers representing bar heights
* `start` → starting index of current subarray
* `end` → ending index of current subarray

---

### **Output:**

* Returns the **maximum rectangular area** that can be formed in the histogram.

---

### **Example 1:**

```
Input: heights = [2, 1, 5, 6, 2, 3], start = 0, end = 5  
Output: 10  
Explanation: The largest rectangle has area 10 (bars with heights 5 and 6)
```

### **Example 2:**

```
Input: heights = [2, 4, 2, 1], start = 0, end = 3  
Output: 6  
Explanation: The largest rectangle has area 6 (bars with heights 2, 4, 2)
```

---

### **Constraints:**

* 1 ≤ n ≤ 10^5
* 0 ≤ heights[i] ≤ 10^9

---

### **Hints / Approach (Divide & Conquer):**

1. **Base Case:** If the subarray has only one bar, the maximum area is the height of that bar.
2. **Divide:** Split the histogram into **two halves**.
3. **Conquer:** Recursively find the **maximum area in the left half** and **right half**.
4. **Combine (Cross Area):**

   * Find the largest rectangle that **spans the middle**.
   * Start from the middle and expand left and right while keeping track of the **minimum height**.
   * Calculate the area as `(right - left + 1) * minHeight`.
5. Return the **maximum of left, right, and cross areas**.

---

✅ **Why this is great for D&C:**

* Shows **splitting the problem into smaller subarrays** and handling a **cross-boundary merge**.
* Teaches **recursive thinking with array ranges**.
* Classic problem for practicing **D&C with optimization in merges**.

---

If you want, I can also **write the full C# divide and conquer implementation for Maximum Rectangular Area in Histogram** so you can directly test it.

Do you want me to do that?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Heap.Level3
{
    internal class TrappingRainWaterUsingHeap
    {
    }
}
/*
     Here’s a clean **problem statement** for your `TrappingRainWaterUsingHeap` class under
`Solve.Patterns.AdvancedStructures.Heap.Level3` 👇

---

## 🧩 **Problem Name:** Trapping Rain Water (Heap Version)

### **Problem Statement:**

Given an integer array `height` representing **elevation map** where the width of each bar is 1, compute how much **water it can trap after raining**.

> Solve this using a **Heap / Priority Queue** approach (priority queue + two-pointer concept).

---

### **Example 1:**

```text
Input: height = [0,1,0,2,1,0,1,3,2,1,2,1]
Output: 6
Explanation: Water trapped at indices 2,4,5,6,9,10 totals 6 units.
```

### **Example 2:**

```text
Input: height = [4,2,0,3,2,5]
Output: 9
```

---

### **Constraints:**

* `0 <= height.length <= 10^5`
* `0 <= height[i] <= 10^4`

---

### **Hint / Approach:**

1. Use a **min-heap** to always process the **lowest boundary** first.
2. Push all boundary bars (first and last) into the heap.
3. While heap is not empty:

   * Pop the smallest bar, check its neighbors.
   * Calculate trapped water as `max(0, minBoundary - neighborHeight)`.
   * Push neighbor into heap if not visited, updating boundary.
4. Continue until all bars are processed.

**Time Complexity:** O(n log n)
**Space Complexity:** O(n)

---

### ✅ **Variants / Bonus:**

* **Two-pointer approach** for O(n) without heap
* 2D Trapping Rain Water problem
* Maximum water trapped **in streams / terrains**

---

I can also provide a **ready-to-use C# skeleton** using `PriorityQueue<(int height,int index), int>` if you want.

Do you want me to write that next?

*/
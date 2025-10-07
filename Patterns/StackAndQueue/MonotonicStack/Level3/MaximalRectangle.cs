using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.MonotonicStack.Level3
{
    internal class MaximalRectangle
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Maximal Rectangle**:

---

## **Problem Name:** Maximal Rectangle

### **Problem Statement:**

Given a **2D binary matrix** filled with `'0'`s and `'1'`s, find the **largest rectangle containing only 1’s** and return its **area**.

---

### **Example 1:**

```
Input: matrix = [
  ["1","0","1","0","0"],
  ["1","0","1","1","1"],
  ["1","1","1","1","1"],
  ["1","0","0","1","0"]
]
Output: 6
Explanation: 
The maximal rectangle of 1's has height 2 and width 3 → area = 6
```

### **Example 2:**

```
Input: matrix = [["0"]]
Output: 0
```

---

### **Constraints:**

* `1 <= matrix.length <= 200`
* `1 <= matrix[0].length <= 200`
* `matrix[i][j]` is `'0'` or `'1'`

---

### **Follow-up / Hint:**

* Treat each **row as the base of a histogram**:

  1. For each row, calculate **heights of consecutive 1’s** above it.
  2. Use **Largest Rectangle in Histogram** algorithm on each row.
* This reduces the problem to **O(rows * cols)** using **monotonic stack**.

---

✅ **Tip for Interviews:**

* This is a **classic 2D extension** of the **Largest Rectangle in Histogram** problem.
* Key insight: **convert rows into histograms** and reuse monotonic stack logic.
* Variants: Maximal square, dynamic updates, or matrices with constraints.

---

If you want, I can **compile all Monotonic Stack + Deque + Expression + Sliding Window problems** into a **single Level 1/2/3 roadmap**, ready for **interview practice**, including **Maximal Rectangle, Trapping Rain Water 2D, and other advanced variants**.

Do you want me to do that?
 
*/
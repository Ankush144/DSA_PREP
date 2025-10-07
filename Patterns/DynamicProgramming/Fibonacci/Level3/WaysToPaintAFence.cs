using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Fibonacci.Level3
{
    internal class WaysToPaintAFence
    {
    }
}
/*
    Here’s a clear **problem statement** for your `WaysToPaintAFence` class in **Fibonacci / Level 3 DP**:

---

## **Problem Name:** Ways to Paint a Fence

### **Problem Statement:**

You have a fence with `n` posts and `k` different colors.

* You want to paint all the posts such that **no more than two adjacent posts have the same color**.
* Return the **total number of ways** to paint the fence.

---

### **Example 1:**

```
Input: n = 3, k = 2
Output: 6
Explanation:
Possible colorings:
1. 1 1 2
2. 1 2 1
3. 1 2 2
4. 2 1 1
5. 2 1 2
6. 2 2 1
```

### **Example 2:**

```
Input: n = 1, k = 3
Output: 3
```

---

### **Constraints:**

* `1 <= n <= 1000`
* `1 <= k <= 1000`

---

### **Hint / Approach:**

* This is a **Fibonacci-like DP problem with constraints**.

* **Recurrence:**

  ```
  same[i] = diff[i-1]      // last two posts same color
  diff[i] = (same[i-1] + diff[i-1]) * (k-1)  // last two posts different
  total[i] = same[i] + diff[i]
  ```

* Base cases:

  * `same[1] = 0`
  * `diff[1] = k`

* Can be optimized to **O(1) space** using only the last state.

---

✅ **Tip for Interviews:**

* Teaches **Fibonacci-like DP with constraints**.
* Variants include:

  * No more than `t` adjacent posts with same color
  * Painting circular fences

---

If you want, I can **write a ready-to-use C# DP solution skeleton** for `WaysToPaintAFence`, optimized with **O(1) space**, so you can start coding immediately.

Do you want me to do that?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level2
{
    public class NonOverlappingIntervals
    {
    }
}
/*
    Absolutely, Ankush! Here’s the **Non-overlapping Intervals** problem explained in a clean, interview-ready format.

---

## **Non-overlapping Intervals – Problem Statement**

**Problem:**

Given a collection of **intervals** where each interval is `[start, end]`, your task is to **remove the minimum number of intervals** so that the remaining intervals are **non-overlapping**.

* Two intervals `[a,b]` and `[c,d]` **overlap** if `b > c`.
* Return the **minimum number of intervals to remove**.

---

### **Input Format**

* Array of intervals `intervals[ ][ ]` of size `n x 2`
* Each interval: `[start, end]`

---

### **Output Format**

* Return an integer — **minimum number of intervals to remove**

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `0 ≤ start ≤ end ≤ 10^9`

---

### **Example 1**

```
Input: [[1,2],[2,3],[3,4],[1,3]]
Output: 1

Explanation:
- Remove interval [1,3] to make remaining intervals [[1,2],[2,3],[3,4]] non-overlapping
- Minimum intervals to remove = 1
```

---

### **Example 2**

```
Input: [[1,2],[1,2],[1,2]]
Output: 2

Explanation:
- Remove two intervals to leave one interval [[1,2]]
```

---

### **Example 3**

```
Input: [[1,2],[2,3]]
Output: 0

Explanation:
- Intervals do not overlap → no removal needed
```

---

### **Hint / Greedy Idea**

1. **Sort intervals by end time** (not start time!)
2. Initialize `end = -∞` and `count = 0`
3. Iterate over intervals:

   * If `current.start >= end` → no overlap → update `end = current.end`
   * Else → overlap → remove interval → `count++`
4. Return `count` → minimum intervals removed

> Pattern: **Greedy + Sorting by end times**

---

If you want, I can **also create a C# skeleton** for Non-overlapping Intervals, ready to implement this greedy solution.

Do you want me to do that?

 */
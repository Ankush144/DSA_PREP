using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level2
{
    public class MergeIntervals
    {
    }
}
/*
    Absolutely, Ankush! Here’s the **Merge Intervals** problem in a clean, interview-ready format.

---

## **Merge Intervals – Problem Statement**

**Problem:**

Given a collection of **intervals**, merge all **overlapping intervals** and return an array of **non-overlapping intervals** that cover all the intervals in the input.

* Each interval is represented as `[start, end]` where `start <= end`.
* Two intervals `[a,b]` and `[c,d]` **overlap** if `b >= c`.

---

### **Input Format**

* Array of intervals `intervals[ ][ ]` of size `n x 2`
* Each interval: `[start, end]`

---

### **Output Format**

* Array of merged intervals, **sorted by start time**, with no overlaps

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `0 ≤ start ≤ end ≤ 10^9`

---

### **Example 1**

```
Input: [[1,3],[2,6],[8,10],[15,18]]
Output: [[1,6],[8,10],[15,18]]

Explanation:
- Intervals [1,3] and [2,6] overlap → merge to [1,6]
- Intervals [8,10] and [15,18] do not overlap → keep as is
```

---

### **Example 2**

```
Input: [[1,4],[4,5]]
Output: [[1,5]]

Explanation:
- Intervals [1,4] and [4,5] overlap at 4 → merge to [1,5]
```

---

### **Hint / Greedy Idea**

1. **Sort intervals by start time**
2. Initialize a `merged` list with the first interval
3. Iterate through the rest of the intervals:

   * If `current.start <= last_merged.end` → merge intervals

     * `last_merged.end = max(last_merged.end, current.end)`
   * Else → append `current` interval
4. Return the `merged` list

> Pattern: **Sort + Merge / Greedy sweep**

---

If you want, I can **also create a C# skeleton** for Merge Intervals, ready for you to implement this greedy solution.

Do you want me to do that?

 */

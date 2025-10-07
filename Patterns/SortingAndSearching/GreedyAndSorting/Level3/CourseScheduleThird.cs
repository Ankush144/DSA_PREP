using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level3
{
    public class CourseScheduleThird
    {
    }
}
/*
    Sure, Ankush! Here’s the **Course Schedule III** problem written in a clean, interview-style format.

---

## **Course Schedule III – Problem Statement**

**Problem:**

You are given **`n` courses**. Each course `i` has:

* `duration[i]` — the number of days it takes to complete the course
* `lastDay[i]` — the last day by which the course must be completed

You can only take **one course at a time**.

Your task is to **find the maximum number of courses** you can take.

---

### **Input Format**

* Array `courses[ ][ ]` of size `n x 2`

  * `courses[i] = [duration, lastDay]`

---

### **Output Format**

* Return an integer — **maximum number of courses** that can be taken

---

### **Constraints**

* `1 ≤ n ≤ 10^4`
* `1 ≤ duration[i], lastDay[i] ≤ 10^4`

---

### **Example 1**

```
Input:
courses = [[100, 200], [200, 1300], [1000, 1250], [2000, 3200]]

Output:
3

Explanation:
- Take courses 0, 1, 2  
- Cannot take course 3 because total days exceed its lastDay
```

---

### **Example 2**

```
Input:
courses = [[1,2],[2,3],[3,4]]

Output:
2
```

---

### **Hint / Greedy Idea**

1. **Sort courses by `lastDay`** ascending → try to take courses with earlier deadlines first
2. Maintain a **max-heap** of course durations for courses taken so far
3. Iterate over courses:

   * Add course duration to `totalTime`
   * If `totalTime > lastDay` → remove **longest duration course** from heap → reduce `totalTime`
4. Heap size at the end → maximum number of courses taken

> Pattern: **Greedy + Heap / Scheduling Optimization**

---

If you want, I can **also create a ready-to-use C# skeleton for Course Schedule III**, so you can practice the greedy + heap approach directly.

Do you want me to do that?

 */

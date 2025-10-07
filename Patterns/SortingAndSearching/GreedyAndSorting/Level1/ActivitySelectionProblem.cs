using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level1
{
    public class ActivitySelectionProblem
    {
    }
}
/*
 Sure, Ankush! Let’s write the **Activity Selection Problem** clearly with a proper **problem statement**, constraints, and example — like you’d see in an interview or competitive programming platform.

---

## **Activity Selection Problem – Problem Statement**

**Problem:**

You are given **N activities** with their **start and finish times**.
You need to select the **maximum number of activities** that can be performed by a single person, assuming that a person can only work on **one activity at a time**.

* Each activity `i` has a start time `start[i]` and finish time `end[i]`.
* Two activities **cannot overlap** — i.e., if you select an activity, the next activity must start after the previous one finishes.

Your task: **Find the maximum number of non-overlapping activities** that can be performed.

---

### **Input Format**

* An integer `N` — number of activities
* Array `start[]` of length N — start times of activities
* Array `end[]` of length N — end times of activities

---

### **Output Format**

* Return an integer — the **maximum number of non-overlapping activities**.

---

### **Constraints**

* `1 ≤ N ≤ 10^5`
* `0 ≤ start[i] < end[i] ≤ 10^9`

> Note: Sorting is allowed for efficient greedy solution.

---

### **Example 1**

```
Input:
N = 6
start = [1, 3, 0, 5, 8, 5]
end   = [2, 4, 6, 7, 9, 9]

Output:
4

Explanation:
The maximum set of non-overlapping activities is:
Activity 0: (1,2)
Activity 1: (3,4)
Activity 3: (5,7)
Activity 4: (8,9)

Total = 4 activities
```

---

### **Example 2**

```
Input:
N = 3
start = [10, 12, 20]
end   = [20, 25, 30]

Output:
2

Explanation:
Select activities (10,20) and (20,30)
```

---

### **Hints / Greedy Idea**

1. **Sort activities by their finish times** (`end[i]`).
2. Initialize `lastFinish = -1`
3. Iterate over sorted activities:

   * If `start[i] > lastFinish` → select this activity
   * Update `lastFinish = end[i]`
4. Count all selected activities → **max number of non-overlapping activities**

---

If you want, I can **also give a full **C# function skeleton** for Activity Selection Problem**, ready for you to implement the greedy logic.

Do you want me to do that?

 */

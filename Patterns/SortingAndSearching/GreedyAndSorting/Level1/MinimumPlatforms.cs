using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level1
{
    public class MinimumPlatforms
    {
    }
}
/*
    Absolutely, Ankush! Here’s the **Minimum Platforms problem** written clearly like an interview-style question.

---

## **Minimum Platforms – Problem Statement**

**Problem:**

You are given the **arrival and departure times** of `n` trains at a railway station.

* Your task is to find the **minimum number of platforms** required so that **no train has to wait**.
* A train can only occupy one platform at a time, and a platform can only be occupied by **one train at a time**.

---

### **Input Format**

* Integer `n` — number of trains
* Array `arrival[ ]` of length `n` — arrival times of trains (24-hour format, e.g., 900, 940, 950, 1100)
* Array `departure[ ]` of length `n` — departure times of trains

---

### **Output Format**

* Return an integer — the **minimum number of platforms** required.

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `0 ≤ arrival[i], departure[i] ≤ 2359`
* Arrival and departure times are **integer representations** of time (HHMM)
* Arrival of a train is always **less than its departure**

---

### **Example 1**

```
Input:
n = 6
arrival = [900, 940, 950, 1100, 1500, 1800]
departure = [910, 1200, 1120, 1130, 1900, 2000]

Output: 3

Explanation:
- Between 950 and 1100, trains 2, 3, 4 are at station simultaneously → 3 platforms needed
```

---

### **Example 2**

```
Input:
n = 3
arrival = [100, 200, 300]
departure = [110, 210, 320]

Output: 1

Explanation:
- No trains overlap in time → only 1 platform needed
```

---

### **Hint / Greedy + Sorting Idea**

1. **Sort** both `arrival` and `departure` arrays.
2. Use **two pointers**:

   * Pointer `i` for arrivals
   * Pointer `j` for departures
3. Iterate:

   * If `arrival[i] <= departure[j]` → need a new platform → increment count
   * Else → a train left → decrement platform count
4. Keep track of **maximum platforms needed at any point** → that’s the answer

> Pattern: **Sort + Sweep Line / Two Pointers**

---

If you want, I can also **give a ready-to-use C# skeleton for Minimum Platforms**, which you can directly practice with this logic.

Do you want me to do that?

 */

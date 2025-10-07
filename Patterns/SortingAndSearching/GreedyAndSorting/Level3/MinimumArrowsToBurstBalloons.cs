using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level3
{
    public class MinimumArrowsToBurstBalloons
    {
    }
}
/*
    Sure, Ankush! Here’s the **Minimum Number of Arrows to Burst Balloons** problem in a clean, interview-style format.

---

## **Minimum Number of Arrows to Burst Balloons – Problem Statement**

**Problem:**

There are several **spherical balloons** in a 2D plane. For each balloon, you are given an interval `[start, end]` representing the **horizontal diameter** of the balloon.

* An arrow can be shot **vertically** along the x-axis.
* A balloon is **burst** if an arrow passes through its interval.
* You can shoot **as many arrows as needed**.

Your task is to **find the minimum number of arrows** that must be shot to burst all balloons.

---

### **Input Format**

* Array of intervals `points[ ][ ]` of size `n x 2`

  * `points[i] = [start, end]`

---

### **Output Format**

* Return an integer — **minimum number of arrows required**

---

### **Constraints**

* `0 ≤ n ≤ 10^5`
* `-10^9 ≤ start < end ≤ 10^9`

---

### **Example 1**

```
Input: points = [[10,16],[2,8],[1,6],[7,12]]

Output: 2

Explanation:
- Shoot one arrow at x = 6 → bursts [2,8] and [1,6]
- Shoot another arrow at x = 11 → bursts [10,16] and [7,12]
- Minimum arrows required = 2
```

---

### **Example 2**

```
Input: points = [[1,2],[3,4],[5,6],[7,8]]

Output: 4

Explanation:
- No overlapping intervals → need one arrow per balloon
```

---

### **Hint / Greedy Idea**

1. **Sort balloons by end point**
2. Initialize `arrowPos = -∞` and `count = 0`
3. Iterate through balloons:

   * If `start[i] > arrowPos` → shoot a new arrow at `end[i]` → increment `count`
   * Else → current arrow already bursts this balloon
4. Return `count` → minimum arrows needed

> Pattern: **Greedy + Sorting by end** (similar to non-overlapping intervals)

---

If you want, I can **also provide a ready-to-use C# skeleton** for this problem, so you can directly implement the greedy solution.

Do you want me to do that?
    
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Bitmask.Level2
{
    internal class AssignmentProblemHungarianOrDPAndBitmask
    {
    }
}
/*
    Here’s a concrete **problem statement** you can put in your `AssignmentProblemHungarianOrDPAndBitmask` class for **Level 2 Bitmask DP**:

---

## **Problem Name:** Minimum Cost Job Assignment

### **Problem Statement:**

You have `N` workers and `N` jobs. Each worker `i` has a cost `cost[i][j]` to perform job `j`.

* Assign each worker exactly **one job**, so that each job is assigned to exactly **one worker**.
* Find the **minimum total cost** to complete all jobs.

---

### **Example 1:**

```
Input: cost = [
  [9, 2, 7],
  [6, 4, 3],
  [5, 8, 1]
]
Output: 10
Explanation:
- Assign worker 0 → job 1 (cost=2)
- Assign worker 1 → job 2 (cost=3)
- Assign worker 2 → job 0 (cost=5)
Total cost = 2 + 3 + 5 = 10
```

### **Example 2:**

```
Input: cost = [
  [1, 2],
  [2, 1]
]
Output: 2
Explanation:
- Assign worker 0 → job 0 (cost=1)
- Assign worker 1 → job 1 (cost=1)
Total cost = 2
```

---

### **Constraints:**

* `1 <= N <= 16` → small enough for bitmask DP
* `0 <= cost[i][j] <= 10^6`

---

### **Hint / Approach:**

* Use **bitmask DP** to encode which jobs have already been assigned:

  * `dp[mask]` = minimum cost to assign jobs in `mask`

* For each worker, try assigning them to any **unassigned job** (bit not set in mask) and update DP:

  ```
  dp[newMask] = min(dp[newMask], dp[mask] + cost[worker][job])
  ```

* Bitmask allows you to efficiently represent **all subsets of jobs**.

* Alternative approach: **Hungarian Algorithm** for optimal assignment (faster for larger N), but **bitmask DP is interview-friendly** for small N.

---

If you want, I can **also write a C# code skeleton for this DP + Bitmask solution** inside your class so you can start practicing immediately.

Do you want me to do that?
 
*/
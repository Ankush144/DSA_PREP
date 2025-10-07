using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Bitmask.Level3
{
    internal class JobAssignmentProblem
    {
    }
}
/*
    Here’s a concrete **problem statement** you can put in your `JobAssignmentProblem` class for **Level 3 Bitmask DP**:

---

## **Problem Name:** Job Assignment Problem (Minimum Cost)

### **Problem Statement:**

You have `N` workers and `N` jobs. Each worker `i` has a cost `cost[i][j]` to perform job `j`.

* Assign each worker **exactly one job**, and each job must be assigned to **exactly one worker**.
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
- Worker 0 → Job 1 (cost=2)
- Worker 1 → Job 2 (cost=3)
- Worker 2 → Job 0 (cost=5)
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
- Worker 0 → Job 0 (cost=1)
- Worker 1 → Job 1 (cost=1)
Total cost = 2
```

---

### **Constraints:**

* `1 <= N <= 16` → small enough for bitmask DP
* `0 <= cost[i][j] <= 10^6`

---

### **Hint / Approach:**

* Use **DP + Bitmask**:

  * **State:** `dp[mask]` = minimum cost to assign jobs in `mask`
  * **Transition:**

    ```
    dp[newMask] = min(dp[newMask], dp[mask] + cost[worker][job])
    ```

    * `mask` encodes which jobs are already assigned
    * `worker` = number of bits set in `mask` (current worker to assign)
* Time complexity: **O(N × 2^N)** → feasible for N ≤ 16

---

✅ **Tip for Interviews:**

* This is a **classic DP + Bitmask problem** for assignment / scheduling.
* Variants include:

  * Some jobs optional
  * Maximum cost instead of minimum
  * Multiple workers per job

---

If you want, I can **write a full C# DP + Bitmask skeleton code for this class**, ready for you to implement and test.

Do you want me to do that?
 
*/
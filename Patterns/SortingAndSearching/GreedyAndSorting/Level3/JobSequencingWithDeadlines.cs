
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level3
{
    public class JobSequencingWithDeadlines
    {
    }
}
/*
    Sure, Ankush! Here’s the **Job Sequencing with Deadlines** problem in a clean, interview-ready format.

---

## **Job Sequencing with Deadlines – Problem Statement**

**Problem:**

You are given **`n` jobs**. Each job `i` has:

* `profit[i]` — the profit earned if the job is completed
* `deadline[i]` — the last day by which the job must be completed

Each job takes **exactly 1 unit of time** to complete.

Your task is to **schedule jobs to maximize total profit**, but:

* Only **one job can be scheduled at a time**
* A job cannot be completed after its deadline

Return the **maximum profit** and optionally the **number of jobs done**.

---

### **Input Format**

* Array `jobs[ ][ ]` of size `n x 2`

  * `jobs[i] = [deadline, profit]`

---

### **Output Format**

* Integer — **maximum total profit**

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `1 ≤ profit[i] ≤ 10^4`
* `1 ≤ deadline[i] ≤ 10^5`

---

### **Example 1**

```
Input:
jobs = [[2,100],[1,19],[2,27],[1,25],[3,15]]

Output:
142

Explanation:
- Schedule job with profit 100 on day 2
- Schedule job with profit 27 on day 1
- Schedule job with profit 15 on day 3
- Total profit = 100 + 27 + 15 = 142
```

---

### **Example 2**

```
Input:
jobs = [[1,10],[2,20],[3,30]]

Output:
60

Explanation:
- Can schedule all jobs as deadlines allow
```

---

### **Hint / Greedy Idea**

1. **Sort jobs by profit in descending order**
2. Initialize a **timeline array** for deadlines
3. Iterate over jobs:

   * Try to schedule each job **as late as possible before its deadline**
   * If a slot is available → assign job, add profit
4. Sum profits → maximum total profit

> Pattern: **Greedy + Scheduling / Deadline Optimization**

---

If you want, I can **also provide a ready-to-use C# skeleton for Job Sequencing with Deadlines**, so you can practice implementing the greedy solution efficiently.

Do you want me to do that?

 */

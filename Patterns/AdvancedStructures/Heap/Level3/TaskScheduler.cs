using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Heap.Level3
{
    internal class TaskScheduler
    {
    }
}
/*
    Here’s a clean **problem statement** for your `TaskScheduler` class under
`Solve.Patterns.AdvancedStructures.Heap.Level3` 👇

---

## 🧩 **Problem Name:** Task Scheduler

### **Problem Statement:**

You are given a **char array** `tasks` representing tasks labeled with capital letters `A-Z`.
Each task takes **1 unit of time** to execute.
There is a **cooling interval** `n` between two same tasks, i.e., between two executions of the same task, at least `n` units of time must pass.

Return the **minimum total time** to finish all tasks.

---

### **Example 1:**

```text
Input: tasks = ['A','A','A','B','B','B'], n = 2
Output: 8
Explanation: One possible schedule:
A → B → idle → A → B → idle → A → B
```

### **Example 2:**

```text
Input: tasks = ['A','A','A','B','B','B'], n = 0
Output: 6
Explanation: No cooling period needed. Execute tasks in any order.
```

---

### **Constraints:**

* `1 <= tasks.length <= 10^4`
* `0 <= n <= 100`
* `tasks[i]` is an uppercase English letter

---

### **Hint / Approach:**

1. Count the frequency of each task.
2. Use a **max-heap** to always pick the task with the **highest remaining count**.
3. Simulate execution in **rounds of size n+1**:

   * Pick up to n+1 tasks with the highest frequency.
   * Decrease their count and push back if remaining > 0.
4. Add **idle time** if less than n+1 tasks are available in a round.

**Time Complexity:** O(n + k log k) where k = number of unique tasks (≤26)
**Space Complexity:** O(k)

---

### ✅ **Variants / Bonus:**

* Tasks with **different durations**
* Tasks with **weights / priorities**
* Find the **actual schedule order** not just total time

---

I can also provide a **ready-to-use C# skeleton** using `PriorityQueue<int,int>` for this if you want.

Do you want me to do that next?
 
*/
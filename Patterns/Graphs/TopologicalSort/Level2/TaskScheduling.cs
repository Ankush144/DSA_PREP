using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.TopologicalSort.Level2
{
    internal class TaskScheduling
    {
    }
}
/*
Here’s a clear, interview-ready problem statement for **Task Scheduling (Topological Sort / Dependency Scheduling)**:

---

## **Problem Name:** Task Scheduling

### **Problem Statement:**

You are given `n` tasks labeled from `0` to `n-1` and a list of **prerequisites** `prerequisites[i] = [a, b]`, meaning you **must complete task `b` before task `a`**.

* Determine a **valid order** to complete all tasks.
* If it is **impossible**, return an empty array `[]`.

---

### **Example 1:**

```
Input: n = 4, prerequisites = [[1,0],[2,1],[3,2]]
Output: [0,1,2,3]
Explanation:
- Tasks can be completed in this order
```

### **Example 2:**

```
Input: n = 3, prerequisites = [[0,1],[1,2],[2,0]]
Output: []
Explanation:
- Cycle exists → impossible to complete all tasks
```

---

### **Constraints:**

* `1 <= n <= 10^5`
* `0 <= prerequisites.length <= 10^5`
* `prerequisites[i].length == 2`
* `0 <= a, b < n`

---

### **Follow-up / Hint:**

* **Approach:** Use **topological sorting**:

  1. **BFS (Kahn’s algorithm):**

     * Count **in-degrees** for all tasks.
     * Start with tasks having in-degree 0.
     * Iteratively remove edges, update in-degrees, and build result.
  2. **DFS:**

     * Detect cycles using recursion stack.
     * Add tasks to post-order list, reverse at the end.

* Time complexity: **O(V + E)**

* Space complexity: **O(V + E)**

---

✅ **Tip for Interviews:**

* Task Scheduling is a **classic dependency / topological sort problem**.
* Variants / Applications:

  * Job scheduling with dependencies
  * Build order for software packages
  * Course or training program ordering

---

If you want, I can continue with **Alien Dictionary, Minimum Height Trees, and other advanced Topological Sort / DFS problems**, so your **Graph + Topo Sort roadmap** is complete.

Do you want me to continue?
 
*/
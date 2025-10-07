using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.TopologicalSort.Level3
{
    internal class BuildOrder
    {
    }
}
/*
     Here’s a clear, interview-ready problem statement for **Build Order (Topological Sort / Dependency Ordering)**:

---

## **Problem Name:** Build Order

### **Problem Statement:**

You are given a list of **projects** and a list of **dependencies**, where each dependency `[a, b]` indicates that **project `b` must be built before project `a`**.

* Determine a **valid build order** of all projects.
* If it is **impossible** (due to a cycle), return an empty array `[]`.

---

### **Example 1:**

```
Input: projects = [0,1,2,3,4,5], dependencies = [[1,0],[2,1],[3,2],[4,2],[5,3]]
Output: [0,1,2,3,4,5]
Explanation:
- One valid order of building all projects
```

### **Example 2:**

```
Input: projects = [0,1,2], dependencies = [[0,1],[1,2],[2,0]]
Output: []
Explanation:
- Cycle exists → impossible to build all projects
```

---

### **Constraints:**

* `1 <= number of projects <= 10^5`
* `0 <= dependencies.length <= 10^5`
* Projects are labeled uniquely (e.g., integers or strings)

---

### **Follow-up / Hint:**

* **Approach:** Use **topological sort**:

  1. **BFS (Kahn’s algorithm):**

     * Compute **in-degree** for all projects
     * Start with projects having in-degree 0
     * Remove edges iteratively, append projects to build order
     * If all projects are added → valid order
  2. **DFS:**

     * Track recursion stack to detect cycles
     * Build post-order list and reverse for final order

* Time complexity: **O(V + E)**

* Space complexity: **O(V + E)**

---

✅ **Tip for Interviews:**

* Build Order is a **classic topological sort / dependency resolution problem**.
* Variants / Applications:

  * Job scheduling
  * Software build systems
  * Task or pipeline execution ordering

---

If you want, I can continue with **Critical Connections, Minimum Height Trees, and advanced DFS/Graph problems**, so your **Graph roadmap** is **fully complete and level-wise** for interview prep.

Do you want me to continue?

*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.TopologicalSort.Level1
{
    internal class CourseScheduleI
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Course Schedule I**:

---

## **Problem Name:** Course Schedule I

### **Problem Statement:**

You are given `numCourses` labeled from `0` to `numCourses - 1` and a list of prerequisites `prerequisites[i] = [a, b]`, meaning you **must take course `b` before course `a`**.

* Determine if it is **possible to finish all courses**.
* Return `true` if possible, otherwise `false`.

---

### **Example 1:**

```
Input: numCourses = 2, prerequisites = [[1,0]]
Output: true
Explanation:
- Take course 0 first, then course 1
```

### **Example 2:**

```
Input: numCourses = 2, prerequisites = [[1,0],[0,1]]
Output: false
Explanation:
- There is a cycle: 0 → 1 → 0
```

---

### **Constraints:**

* `1 <= numCourses <= 10^5`
* `0 <= prerequisites.length <= 5 * 10^4`
* `prerequisites[i].length == 2`
* `0 <= a, b < numCourses`

---

### **Follow-up / Hint:**

* **Approach:** Use **topological sorting** to detect cycles:

  1. **BFS (Kahn’s algorithm):**

     * Count **in-degrees** for each course.
     * Initialize queue with courses having in-degree 0.
     * Remove edges and update in-degrees; if all courses are removed → possible.
  2. **DFS:**

     * Perform DFS and track visited and recursion stack to detect cycles.

* Time complexity: **O(V + E)**

* Space complexity: **O(V + E)**

---

✅ **Tip for Interviews:**

* Course Schedule I is a **classic cycle detection / topo sort problem**.
* Variants / Applications:

  * Job scheduling
  * Task dependency resolution
  * Build systems / package installation order

---

If you want, I can continue with **Course Schedule II**, **Alien Dictionary**, and other **Topological Sort problems**, so your **Graph + Topo Sort roadmap** is complete.

Do you want me to continue?
 
*/
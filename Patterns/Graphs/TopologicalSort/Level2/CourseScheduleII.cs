using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.TopologicalSort.Level2
{
    internal class CourseScheduleII
    {
    }
}
/*
     Here’s a clear, interview-ready problem statement for **Course Schedule II**:

---

## **Problem Name:** Course Schedule II

### **Problem Statement:**

You are given `numCourses` labeled from `0` to `numCourses - 1` and a list of prerequisites `prerequisites[i] = [a, b]`, meaning you **must take course `b` before course `a`**.

* Return a **valid order of courses** you can take to finish all courses.
* If it is **impossible**, return an empty array `[]`.

---

### **Example 1:**

```
Input: numCourses = 2, prerequisites = [[1,0]]
Output: [0,1]
Explanation:
- Take course 0 first, then course 1
```

### **Example 2:**

```
Input: numCourses = 2, prerequisites = [[1,0],[0,1]]
Output: []
Explanation:
- There is a cycle → impossible to finish all courses
```

---

### **Constraints:**

* `1 <= numCourses <= 10^5`
* `0 <= prerequisites.length <= 5 * 10^4`
* `prerequisites[i].length == 2`
* `0 <= a, b < numCourses`

---

### **Follow-up / Hint:**

* **Approach:** Use **topological sorting** to determine a valid order:

  1. **BFS (Kahn’s algorithm):**

     * Compute **in-degree** for each course.
     * Initialize queue with courses having in-degree 0.
     * Iteratively remove edges and append courses to result order.
     * If all courses are added → valid order.
  2. **DFS:**

     * Perform DFS, track recursion stack, and build post-order list.
     * Reverse the post-order list for valid topological order.

* Time complexity: **O(V + E)**

* Space complexity: **O(V + E)**

---

✅ **Tip for Interviews:**

* Course Schedule II is a **classic topo sort problem with output order**.
* Variants / Applications:

  * Job scheduling with prerequisites
  * Build systems and dependency resolution
  * Task execution ordering

---

If you want, I can continue with **Alien Dictionary, Tasks Scheduling, and other advanced Topo Sort problems**, to complete your **Graph + Topological Sort roadmap**.

Do you want me to continue?

*/
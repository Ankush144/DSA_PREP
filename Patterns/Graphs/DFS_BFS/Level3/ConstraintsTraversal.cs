using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DFS_BFS.Level3
{
    internal class ConstraintsTraversal
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for a **DFS/BFS Traversal with Constraints** (often asked as a grid or graph variant in interviews):

---

## **Problem Name:** Graph / Grid Traversal with Constraints

### **Problem Statement:**

Given a **graph** or **2D grid**, perform a traversal starting from a given node or cell with the following **constraints**:

1. You can move to a neighbor only if it satisfies a **specific condition** (e.g., certain value, weight, or color).
2. Return **all reachable nodes/cells** or **count of nodes/cells reachable** under the constraints.

* Constraints can be:

  * Only certain heights or weights (grid/graph)
  * Limited number of steps
  * Must avoid obstacles or forbidden cells

---

### **Example 1:**

```
Input: grid = [
  [1,2,3],
  [2,3,4],
  [3,4,5]
], start = (0,0), maxStep = 1

Constraint: Move to neighbor only if value <= current + maxStep

Output: [(0,0),(0,1),(1,0)]
Explanation: 
- Start at (0,0)=1
- Can move to (0,1)=2 and (1,0)=2 (1+1=2)
- Cannot move to (0,2)=3 or (1,1)=3 because 3 > 1+1
```

### **Example 2:**

```
Input: grid = [
  [0,0,1],
  [0,1,0],
  [1,0,0]
], start = (0,0)

Constraint: Only move to cells with value 0

Output: [(0,0),(0,1),(1,0)]
```

---

### **Constraints:**

* `1 <= grid.length, grid[0].length <= 100`
* `0 <= grid[i][j] <= 10^6` (for value-based constraints)
* `start` is a valid cell within the grid
* Traversal is 4-directional (up/down/left/right) unless specified

---

### **Follow-up / Hint:**

* Solve using **DFS or BFS**:

  1. Keep a `visited` array or set.
  2. Explore neighbors only if they **satisfy the constraint**.
  3. Recursively (DFS) or iteratively (BFS) explore all reachable nodes.
* Variants:

  * Limit the **number of steps or distance**
  * Maximize / minimize a value along the path

---

✅ **Tip for Interviews:**

* This type of problem tests **basic traversal + condition checking**.
* Often appears in **grid puzzles, pathfinding, or BFS/DFS mock interviews**.
* Good preparation for **customized graph/grid traversal problems**.

---

If you want, I can now continue with **Topological Sort problems** like **Course Schedule I/II, Alien Dictionary**, and so on, keeping the **interview-ready format**, so your Graph folder roadmap is complete.

Do you want me to continue?

*/
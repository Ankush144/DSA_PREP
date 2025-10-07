using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.ShortestPaths.Level1
{
    internal class MinStepsMatrix
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Minimum Steps in a Matrix (Grid BFS)**:

---

## **Problem Name:** Minimum Steps in a Matrix

### **Problem Statement:**

Given an `m x n` **matrix** `grid` where:

* `0` represents a **walkable cell**
* `1` represents an **obstacle**

And given a **start cell** `(sx, sy)` and a **target cell** `(tx, ty)`, find the **minimum number of steps** to reach the target from the start.

* Movement is allowed in **4 directions**: up, down, left, right.
* Return `-1` if the target is **unreachable**.

---

### **Example 1:**

```
Input: grid = [
  [0,0,0],
  [0,1,0],
  [0,0,0]
], start = (0,0), target = (2,2)

Output: 4
Explanation:
Shortest path: (0,0) → (0,1) → (0,2) → (1,2) → (2,2)
```

### **Example 2:**

```
Input: grid = [
  [0,1],
  [1,0]
], start = (0,0), target = (1,1)

Output: -1
Explanation:
Target is unreachable
```

---

### **Constraints:**

* `1 <= m, n <= 1000`
* `grid[i][j]` is `0` or `1`
* `0 <= sx, tx < m`
* `0 <= sy, ty < n`

---

### **Follow-up / Hint:**

* This is a **classic BFS problem** on a grid:

  1. Initialize a **queue** with `(sx, sy)` and distance `0`.
  2. Maintain a **visited matrix** to avoid revisiting cells.
  3. For each cell, explore **4 neighbors** if walkable and unvisited.
  4. Increment distance at each level of BFS.
  5. Stop when reaching the target.

* Variants:

  * Include **diagonal moves**
  * Weighted cells → use **Dijkstra**
  * Multiple start points → **multi-source BFS**

---

✅ **Tip for Interviews:**

* Often appears as **shortest path in maze / minimum moves / robot movement problems**.
* Key skills: BFS level-tracking, visited marking, grid traversal patterns.

---

If you want, I can continue and give **all remaining Grid + BFS/DFS shortest path problems**, so your **Graphs + BFS/DFS folder roadmap** is complete and **level-wise**.

Do you want me to do that?

*/
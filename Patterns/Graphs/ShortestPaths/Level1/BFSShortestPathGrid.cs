using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.ShortestPaths.Level1
{
    internal class BFSShortestPathGrid
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **BFS Shortest Path in Grid**:

---

## **Problem Name:** BFS Shortest Path in Grid

### **Problem Statement:**

Given a 2D grid `grid` of size `m x n`, where:

* `0` represents a **walkable cell**
* `1` represents an **obstacle**

You are also given a **start cell** `(sx, sy)` and a **target cell** `(tx, ty)`.

* Find the **length of the shortest path** from start to target using **4-directional movement** (up, down, left, right).
* Return `-1` if no path exists.

---

### **Example 1:**

```
Input: grid = [
  [0,0,0],
  [1,1,0],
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
No path exists
```

---

### **Constraints:**

* `1 <= m, n <= 1000`
* `grid[i][j]` is `0` or `1`
* `0 <= sx, tx < m`
* `0 <= sy, ty < n`

---

### **Follow-up / Hint:**

* Use **BFS** for shortest path in an unweighted grid:

  1. Initialize a **queue** with the start cell.
  2. Maintain a **visited matrix** to avoid revisiting cells.
  3. For each cell, explore **4 neighbors** if walkable and unvisited.
  4. Keep track of **distance from start**.
  5. Stop when reaching the target.

* Variants:

  * Include **diagonal moves**
  * Weighted grid → use **Dijkstra** instead of BFS
  * Multiple targets / shortest path to all cells

---

✅ **Tip for Interviews:**

* BFS in grid is a **classic pattern**.
* Helps with **maze problems, shortest path in grids, flood-fill variations, and multi-source BFS**.

---

If you want, I can continue and provide **all BFS/DFS + Shortest Path / Grid traversal problem statements**, so your **Graph + BFS/DFS folder roadmap** is complete and level-wise.

Do you want me to do that?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DFS_BFS.Level1
{
    internal class NumberOfIslands
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Number of Islands**:

---

## **Problem Name:** Number of Islands

### **Problem Statement:**

Given a 2D grid `grid` consisting of `'1'`s (land) and `'0'`s (water), **count the number of islands**.

* An **island** is formed by connecting **adjacent lands horizontally or vertically**.
* You may assume all four edges of the grid are surrounded by water.

---

### **Example 1:**

```
Input: grid = [
  ["1","1","1","1","0"],
  ["1","1","0","1","0"],
  ["1","1","0","0","0"],
  ["0","0","0","0","0"]
]
Output: 1
Explanation: There is only one connected group of '1's → 1 island
```

### **Example 2:**

```
Input: grid = [
  ["1","1","0","0","0"],
  ["1","1","0","0","0"],
  ["0","0","1","0","0"],
  ["0","0","0","1","1"]
]
Output: 3
Explanation: There are three separate islands
```

---

### **Constraints:**

* `1 <= grid.length, grid[0].length <= 300`
* `grid[i][j]` is either `'0'` or `'1'`

---

### **Follow-up / Hint:**

* Can be solved using **DFS**, **BFS**, or **Union-Find (DSU)**:

  1. **DFS/BFS**: Visit each unvisited `'1'`, mark all connected lands as visited.
  2. **DSU**: Treat each `'1'` as a node and union adjacent lands; count unique parents.

---

✅ **Tip for Interviews:**

* This is a **classic grid + DFS/BFS problem**.
* Variants include:

  * **Number of Distinct Islands** (islands with different shapes)
  * **Max Area of Island**
  * **Perimeter of Island**

---

If you want, I can now **give you the next DFS/BFS grid/graph problem statements** like **Cycle Detection**, **Bipartite Check**, **Surrounded Regions**, all in **interview-ready format**.

Do you want me to do that?

*/
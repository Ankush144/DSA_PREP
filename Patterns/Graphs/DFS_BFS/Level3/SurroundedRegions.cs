using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DFS_BFS.Level3
{
    internal class SurroundedRegions
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Surrounded Regions**:

---

## **Problem Name:** Surrounded Regions

### **Problem Statement:**

Given a 2D board containing `'X'` and `'O'`, **capture all regions surrounded by `'X'`**.

* A region is **captured** by flipping all `'O'`s into `'X'`s in that region.
* A region is **surrounded** if it is **completely enclosed by `'X'`** (i.e., no `'O'` on the border of the board).

---

### **Example 1:**

```
Input: board = [
  ["X","X","X","X"],
  ["X","O","O","X"],
  ["X","X","O","X"],
  ["X","O","X","X"]
]
Output: [
  ["X","X","X","X"],
  ["X","X","X","X"],
  ["X","X","X","X"],
  ["X","O","X","X"]
]
Explanation:
- The 'O's at (1,1),(1,2),(2,2) are completely surrounded → flipped to 'X'
- The 'O' at (3,1) is on the border → remains 'O'
```

### **Example 2:**

```
Input: board = [["X"]]
Output: [["X"]]
Explanation:
No 'O' to capture
```

---

### **Constraints:**

* `1 <= board.length, board[0].length <= 200`
* `board[i][j]` is `'X'` or `'O'`

---

### **Follow-up / Hint:**

* Can be solved using **DFS or BFS from the borders**:

  1. Identify all `'O'`s on the **border** and mark all connected `'O'`s as **safe**.
  2. Flip all **unmarked `'O'`s** to `'X'`.
* Alternatively, use **Union-Find (DSU)** to group safe regions.

---

✅ **Tip for Interviews:**

* This is a **classic DFS/BFS grid problem**.
* Variants:

  * Count the number of surrounded regions
  * Capture regions with **diagonal connections**
  * Dynamic updates (adding/removing borders)

---

If you want, I can continue with **Topological Sort problems** next, like **Course Schedule I/II, Alien Dictionary**, so your **Graphs roadmap** is complete.

Do you want me to continue?
 
*/
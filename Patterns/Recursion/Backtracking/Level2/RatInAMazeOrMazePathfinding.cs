using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level2
{
    internal class RatInAMazeOrMazePathfinding
    {
    }
}
/*
    Here’s a detailed **problem statement** for **Rat in a Maze / Maze Pathfinding** using **Backtracking**:

---

### **Problem: Rat in a Maze**

**Problem Statement:**
Given a `N×N` maze represented as a 2D matrix:

* `1` → open path
* `0` → blocked path

Find **all possible paths** for a rat to move from the **top-left corner (0,0)** to the **bottom-right corner (N-1,N-1)**.

* The rat can move **only in 4 directions**: Up, Down, Left, Right.
* A path is valid if the rat only moves through cells with `1`.
* You need to return all paths as a list of strings representing the sequence of moves:

  * `'U'` → Up
  * `'D'` → Down
  * `'L'` → Left
  * `'R'` → Right

---

### **Function Signature (C#):**

```csharp
List<string> FindPaths(int[][] maze, int n);
```

---

### **Input:**

* `maze` → 2D array of integers (0 or 1)
* `n` → size of the maze (n × n)

---

### **Output:**

* A list of strings representing all valid paths from `(0,0)` to `(n-1,n-1)`.

---

### **Example 1:**

```
Input: 
maze = [
  [1, 0, 0, 0],
  [1, 1, 0, 1],
  [1, 1, 0, 0],
  [0, 1, 1, 1]
], n = 4

Output: ["DDRDRR", "DRDDRR"]
Explanation: The rat can take two distinct paths to reach the destination.
```

---

### **Example 2:**

```
Input: 
maze = [[1, 0], [1, 1]], n = 2
Output: ["DR"]
```

---

### **Hints / Approach (Backtracking):**

1. **Recursive Backtracking Template:**

   * Keep a **current path string** representing moves so far.
   * For each cell, try moving in **all four directions** if it’s valid and not visited.
   * Mark the current cell as **visited** before recursion.
   * Unmark (backtrack) after recursion to explore other paths.

2. **Base Case:**

   * If the rat reaches `(n-1, n-1)`, add the current path to the results.

3. **Optimizations:**

   * Use a **visited matrix** to avoid cycles.
   * Prune paths where the next cell is out of bounds or blocked.

---

### **Why this is great for Backtracking:**

* Classic **maze-solving problem**.
* Teaches **exploring all possible paths with constraints**.
* Foundation for problems like **Sudoku solving, grid pathfinding, and flood fill algorithms**.

---

If you want, I can **write the full C# backtracking implementation for Rat in a Maze**, returning all paths efficiently.

Do you want me to do that?
 
*/
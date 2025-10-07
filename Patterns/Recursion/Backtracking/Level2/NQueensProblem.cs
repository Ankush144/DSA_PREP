using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level2
{
    internal class NQueensProblem
    {
    }
}

/*
    Here’s a detailed **problem statement** for the **N-Queens Problem** using **Backtracking**:

---

### **Problem: N-Queens Problem**

**Problem Statement:**
The N-Queens problem is to place **N chess queens** on an **N×N chessboard** so that no two queens threaten each other.

* A queen can attack horizontally, vertically, and diagonally.
* Return **all distinct solutions** to the N-Queens problem.

Each solution contains a board configuration represented as a list of strings:

* `'Q'` represents a queen.
* `'.'` represents an empty space.

---

### **Function Signature (C#):**

```csharp
List<List<string>> SolveNQueens(int n);
```

---

### **Input:**

* `n` → size of the chessboard and number of queens (1 ≤ n ≤ 15)

---

### **Output:**

* A list of all valid board configurations, each configuration is a list of strings.

---

### **Example 1:**

```
Input: n = 4
Output: 
[
 [".Q..",
  "...Q",
  "Q...",
  "..Q."],

 ["..Q.",
  "Q...",
  "...Q",
  ".Q.."]
]
Explanation: There are 2 solutions for a 4x4 board.
```

---

### **Example 2:**

```
Input: n = 1
Output: [["Q"]]
```

---

### **Hints / Approach (Backtracking):**

1. **Recursive Backtracking Template:**

   * Place queens **row by row**.
   * For each row, try placing a queen in **each column**.
   * Check if placing the queen is **safe** (no other queen in the same column, diagonal, or anti-diagonal).
   * If safe, place the queen and recurse for the next row.
   * Backtrack: remove the queen after recursion.

2. **Use Sets or Arrays for Fast Safety Check:**

   * `cols` → tracks occupied columns
   * `diag1` → tracks occupied `/` diagonals (row + col)
   * `diag2` → tracks occupied `\` diagonals (row - col)

3. **Base Case:**

   * If all `n` rows are filled safely, record the board as a solution.

---

### **Why this is great for Backtracking:**

* Classic **constraint satisfaction problem**.
* Teaches **pruning invalid paths** early.
* Foundation for other **board-based backtracking problems** like Sudoku or Knights problem.

---

If you want, I can **write the full C# backtracking implementation for N-Queens**, including **all optimizations for fast column/diagonal checks**.

Do you want me to do that?
 
*/
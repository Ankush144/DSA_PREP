using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level2
{
    internal class SudokuSolver
    {
    }
}

/*
    Here’s a detailed **problem statement** for **Sudoku Solver** using **Backtracking**:

---

### **Problem: Sudoku Solver**

**Problem Statement:**
Write a program to solve a **partially filled 9×9 Sudoku board**.

* The Sudoku board is a 2D array of characters (`'1'`–`'9'` and `'.'` for empty cells).
* Fill the empty cells so that the board becomes a valid Sudoku:

  1. Each row contains digits `1–9` exactly once.
  2. Each column contains digits `1–9` exactly once.
  3. Each 3×3 sub-grid contains digits `1–9` exactly once.

You must use **backtracking** to fill the board.

---

### **Function Signature (C#):**

```csharp
void SolveSudoku(char[][] board);
```

---

### **Input:**

* `board` → 9×9 2D array of characters (`'1'`–`'9'` and `'.'`)

---

### **Output:**

* Modify the input `board` **in-place** to a valid solved Sudoku.

---

### **Example 1:**

```
Input: 
board = 
[['5','3','.','.','7','.','.','.','.'],
 ['6','.','.','1','9','5','.','.','.'],
 ['.','9','8','.','.','.','.','6','.'],
 ['8','.','.','.','6','.','.','.','3'],
 ['4','.','.','8','.','3','.','.','1'],
 ['7','.','.','.','2','.','.','.','6'],
 ['.','6','.','.','.','.','2','8','.'],
 ['.','.','.','4','1','9','.','.','5'],
 ['.','.','.','.','8','.','.','7','9']]

Output:
board =
[['5','3','4','6','7','8','9','1','2'],
 ['6','7','2','1','9','5','3','4','8'],
 ['1','9','8','3','4','2','5','6','7'],
 ['8','5','9','7','6','1','4','2','3'],
 ['4','2','6','8','5','3','7','9','1'],
 ['7','1','3','9','2','4','8','5','6'],
 ['9','6','1','5','3','7','2','8','4'],
 ['2','8','7','4','1','9','6','3','5'],
 ['3','4','5','2','8','6','1','7','9']]
```

---

### **Hints / Approach (Backtracking):**

1. **Recursive Backtracking Template:**

   * Start from the top-left cell and move **row by row, column by column**.
   * If a cell is empty (`'.'`), try placing digits `'1'`–`'9'` one by one.
   * For each digit, **check if it’s valid**:

     * Not in the same row
     * Not in the same column
     * Not in the same 3×3 sub-grid
   * If valid, place the digit and **recurse** to the next cell.
   * If the recursion fails, **remove the digit** (backtrack) and try the next one.

2. **Base Case:**

   * If all cells are filled, the board is solved.

3. **Optimizations:**

   * Use **hash sets** or **boolean arrays** for faster row/column/sub-grid checks.
   * Fill cells with fewer possibilities first (optional advanced optimization).

---

### **Why this is great for Backtracking:**

* Classic **constraint satisfaction problem**.
* Teaches **pruning invalid choices early**.
* Foundation for other **puzzle-solving problems** and **game AI algorithms**.

---

If you want, I can **write the full C# backtracking implementation for Sudoku Solver**, including all optimizations for checking row, column, and sub-grid validity efficiently.

Do you want me to do that?

 */
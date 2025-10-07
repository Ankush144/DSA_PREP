using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level2
{
    internal class WordSearch
    {
    }
}
/*
    Here’s a detailed **problem statement** for **Word Search** using **Backtracking**:

---

### **Problem: Word Search**

**Problem Statement:**
Given a 2D board of characters and a string `word`, determine if the `word` exists in the grid.

* The word can be constructed from letters of sequentially adjacent cells, **horizontally or vertically**.
* The same letter cell may **not** be used more than once.

Return `true` if the word exists in the board, otherwise `false`.

---

### **Function Signature (C#):**

```csharp
bool Exist(char[][] board, string word);
```

---

### **Input:**

* `board` → 2D array of characters (m × n)
* `word` → string to search

---

### **Output:**

* Boolean: `true` if the word exists, `false` otherwise

---

### **Example 1:**

```
Input: board = [
  ['A','B','C','E'],
  ['S','F','C','S'],
  ['A','D','E','E']
], word = "ABCCED"

Output: true
Explanation: The path is A → B → C → C → E → D
```

### **Example 2:**

```
Input: board = [
  ['A','B','C','E'],
  ['S','F','C','S'],
  ['A','D','E','E']
], word = "SEE"

Output: true
```

### **Example 3:**

```
Input: board = [
  ['A','B','C','E'],
  ['S','F','C','S'],
  ['A','D','E','E']
], word = "ABCB"

Output: false
```

---

### **Hints / Approach (Backtracking):**

1. **Recursive Backtracking Template:**

   * Start from each cell in the board.
   * If the cell matches the current character in `word`, recursively explore its **4 neighbors** (up, down, left, right).
   * Mark the current cell as **visited** (e.g., temporarily change it to a special character).
   * Backtrack: restore the cell after exploring.

2. **Base Case:**

   * If all characters in `word` are matched, return `true`.
   * If the cell is out of bounds, already visited, or does not match, return `false`.

3. **Optimizations:**

   * Use **pruning**: if the remaining letters are more than remaining cells in board, return false early.
   * Optionally, preprocess the board to count character frequency to quickly reject impossible words.

---

### **Why this is great for Backtracking:**

* Classic **grid-based pathfinding problem**.
* Teaches **exploring all possibilities with constraints**.
* Foundation for problems like **maze solving, N-Rooks/Queens variations, or puzzle games**.

---

If you want, I can **write the full C# backtracking implementation for Word Search**, optimized to handle large boards efficiently.

Do you want me to do that?
 
*/
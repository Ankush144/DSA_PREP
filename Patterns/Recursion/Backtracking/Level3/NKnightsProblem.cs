using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level3
{
    public class NKnightsProblem
    {
    }
}
/*
    Here’s a detailed **problem statement** for the **N-Knights Problem** using **Backtracking**:

---

### **Problem: N-Knights Problem**

**Problem Statement:**
Place **N knights** on an **N×N chessboard** such that no two knights attack each other.

* A knight moves in an **L-shape**: two cells in one direction and one cell perpendicular.
* Return **all possible configurations** where knights can be placed safely.

Each configuration can be represented as a list of strings:

* `'K'` → knight
* `'.'` → empty cell

---

### **Function Signature (C#):**

```csharp
List<List<string>> SolveNKnights(int n);
```

---

### **Input:**

* `n` → size of the chessboard (n × n)

---

### **Output:**

* A list of all valid board configurations.
* Each configuration is a list of strings representing the board.

---

### **Example (N = 3):**

```
Input: n = 3
Output: 
[
 ["K..",
  "...",
  "..K"],

 ["..K",
  "...",
  "K.."]
]
Explanation: Only 2 valid configurations where 3 knights do not attack each other.
```

---

### **Hints / Approach (Backtracking):**

1. **Recursive Backtracking Template:**

   * Place knights **row by row** (or cell by cell).
   * For each cell, check if placing a knight is **safe** (no other knight attacks it).
   * If safe, place the knight, recurse to the next knight or cell.
   * Backtrack: remove the knight to explore other possibilities.

2. **Knight Attack Check:**

   * A knight can attack 8 positions from `(r, c)`:

     ```
     (r-2, c-1), (r-2, c+1), (r-1, c-2), (r-1, c+2),
     (r+1, c-2), (r+1, c+2), (r+2, c-1), (r+2, c+1)
     ```
   * Only consider positions **within bounds** of the board.

3. **Base Case:**

   * If `N` knights are placed safely, record the configuration.

4. **Optimization:**

   * Use a **board array** to mark knight positions.
   * Optionally, maintain an **attacked matrix** to speed up safety checks.

---

### **Why this is great for Backtracking:**

* Classic **constraint satisfaction problem**.
* Teaches **recursive exploration with constraints**.
* Foundation for **other chess-based problems** like N-Queens or N-Rooks.

---

If you want, I can **write a full C# backtracking implementation for N-Knights**, generating all valid configurations efficiently.

Do you want me to do that?
 
*/
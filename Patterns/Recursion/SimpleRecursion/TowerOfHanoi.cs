using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class TowerOfHanoi
    {
    }
}

/*
    Sure, Ankush! Here’s the **Tower of Hanoi** problem in a clean, interview-ready format.

---

## **Tower of Hanoi – Problem Statement**

**Problem:**

Given `n` disks and three rods (source, auxiliary, destination), **move all disks** from the **source rod** to the **destination rod** following these rules:

1. Only one disk can be moved at a time.
2. A disk can only be placed on top of a larger disk or an empty rod.
3. All disks start on the source rod in decreasing size from bottom to top.

* Print all the moves required to solve the problem recursively.

---

### **Input Format**

* Integer `n` → number of disks
* Rod names (usually `"A"`, `"B"`, `"C"`)

---

### **Output Format**

* Sequence of moves in the format: `"Move disk X from rod A to rod B"`

---

### **Constraints**

* `1 ≤ n ≤ 20`

---

### **Example 1**

```
Input: n = 2
Output:
Move disk 1 from rod A to rod B
Move disk 2 from rod A to rod C
Move disk 1 from rod B to rod C
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If `n == 1`, move disk from **source** to **destination** and return
2. Recursive case:

   * Move `n-1` disks from **source** to **auxiliary** rod
   * Move the `nth` disk from **source** to **destination** rod
   * Move `n-1` disks from **auxiliary** to **destination** rod

> Pattern: **Backtracking / Divide & Conquer / Recursion**

---

If you want, I can also **write a ready-to-use C# recursive function** for Tower of Hanoi that prints all moves.

Do you want me to do that?

 */
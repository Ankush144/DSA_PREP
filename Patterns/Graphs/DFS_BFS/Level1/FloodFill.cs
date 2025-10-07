using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DFS_BFS.Level1
{
    internal class FloodFill
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Flood Fill**:

---

## **Problem Name:** Flood Fill

### **Problem Statement:**

Given a **2D grid** `image` representing pixels of an image, perform a **flood fill** on the starting pixel `(sr, sc)` with a new color `newColor`.

* The flood fill should change the color of **all pixels connected 4-directionally** (up, down, left, right) to the starting pixel and having the **same original color**.
* Return the **modified image** after performing the flood fill.

---

### **Example 1:**

```
Input: image = [[1,1,1],
                [1,1,0],
                [1,0,1]],
       sr = 1, sc = 1, newColor = 2
Output: [[2,2,2],
         [2,2,0],
         [2,0,1]]
Explanation:
Start at pixel (1,1) with color 1.
All 4-directionally connected pixels with color 1 are changed to 2.
```

### **Example 2:**

```
Input: image = [[0,0,0],[0,1,1]], sr = 1, sc = 1, newColor = 1
Output: [[0,0,0],[0,1,1]]
Explanation:
Starting pixel already has the new color → no changes.
```

---

### **Constraints:**

* `1 <= image.length, image[0].length <= 50`
* `0 <= image[i][j], newColor < 2^16`
* `0 <= sr < image.length`
* `0 <= sc < image[0].length`

---

### **Follow-up / Hint:**

* Can be solved using **DFS** or **BFS**:

  1. Use a **visited set or modify in place** to avoid revisiting.
  2. Recursively (DFS) or iteratively (BFS with queue) explore 4-directionally connected pixels.
  3. Change color of pixels matching the **original starting color**.

---

✅ **Tip for Interviews:**

* This is essentially **DFS/BFS on a grid**.
* Variants:

  * Count the number of regions (connected components in a grid)
  * Boundary fill / diagonal connectivity

---

If you want, I can continue giving **all DFS/BFS grid and graph problems** with **problem statements** for your **interview roadmap**, like **Number of Islands, Connected Components, Cycle Detection**, etc.

Do you want me to do that?

*/
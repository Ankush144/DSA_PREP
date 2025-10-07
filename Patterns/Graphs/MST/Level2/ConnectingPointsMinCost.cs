using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.MST.Level2
{
    internal class ConnectingPointsMinCost
    {
    }
}
/*
   Here’s a clear, interview-ready problem statement for **Connecting Points / Minimum Cost to Connect All Points**:

---

## **Problem Name:** Minimum Cost to Connect All Points

### **Problem Statement:**

Given an array of points `points[i] = [xi, yi]` on a 2D plane, connect all points such that the **total cost is minimized**.

* The **cost to connect two points** `[xi, yi]` and `[xj, yj]` is the **Manhattan distance**:

  ```
  cost = |xi - xj| + |yi - yj|
  ```

* Return the **minimum total cost** to connect all points.

* You can connect any two points directly; the resulting connections must form a **spanning tree** (all points connected).

---

### **Example 1:**

```
Input: points = [[0,0],[2,2],[3,10],[5,2],[7,0]]
Output: 20
Explanation: 
- One possible MST: 
  Connect [0,0]-[2,2], [2,2]-[5,2], [5,2]-[7,0], [2,2]-[3,10]
- Total cost = 2+3+7+8=20
```

### **Example 2:**

```
Input: points = [[3,12],[-2,5],[-4,1]]
Output: 18
```

---

### **Constraints:**

* `1 <= points.length <= 1000`
* `-10^6 <= xi, yi <= 10^6`
* All points are distinct

---

### **Follow-up / Hint:**

* This is a **classic Minimum Spanning Tree problem**.
* Can be solved using either:

  1. **Kruskal’s algorithm with DSU:**

     * Treat each pair of points as an edge with weight = Manhattan distance.
     * Sort all edges and apply Kruskal’s MST algorithm.
  2. **Prim’s algorithm:**

     * Start from any point, iteratively add the nearest unconnected point.
* Time complexity:

  * Kruskal: O(E log E), E = n*(n-1)/2
  * Prim: O(n^2) or O(n log n) with min-heap optimizations

---

✅ **Tip for Interviews:**

* This problem **bridges geometry + MST concepts**.
* Variants include:

  * Euclidean distance instead of Manhattan
  * Connecting 3D points
  * Online / dynamic point additions

---

If you want, I can **compile all your Graph + MST + DSU problems** into a **level-wise folder structure**, fully ready for interview practice.

Do you want me to do that?

*/
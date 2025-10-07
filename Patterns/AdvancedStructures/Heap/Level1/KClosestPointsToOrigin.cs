using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Heap.Level1
{
    internal class KClosestPointsToOrigin
    {
    }
}
/*
    Here’s a clean **problem statement** for your `KClosestPointsToOrigin` class under
`Solve.Patterns.AdvancedStructures.Heap.Level1` 👇

---

## 🧩 **Problem Name:** K Closest Points to Origin

### **Problem Statement:**

You are given an array of points `points[i] = [x_i, y_i]` on a 2D plane.
Return the **k points closest to the origin (0, 0)**.

* The distance is calculated using **Euclidean distance**:
  [
  \text{distance} = \sqrt{x_i^2 + y_i^2}
  ]
* You may return the answer in **any order**.
* Use a **Heap / Priority Queue** to solve efficiently.

---

### **Example 1:**

```text
Input: points = [[1,3],[-2,2],[5,8],[0,1]], k = 2
Output: [[-2,2],[0,1]]
Explanation: 
Distances: [sqrt(10), sqrt(8), sqrt(89), sqrt(1)]
Closest 2 points: [0,1], [-2,2]
```

### **Example 2:**

```text
Input: points = [[3,3],[5,-1],[-2,4]], k = 2
Output: [[3,3],[-2,4]]
```

---

### **Constraints:**

* `1 <= k <= points.length <= 10^5`
* `-10^4 <= x_i, y_i <= 10^4`

---

### **Hint / Approach:**

1. Use a **max-heap** of size `k` to maintain the k closest points.
2. For each point:

   * Compute its distance to origin.
   * If heap has less than k elements → push it.
   * If heap is full and current distance < max distance in heap → replace max.
3. Finally, the heap contains the k closest points.

**Time Complexity:** O(n log k)
**Space Complexity:** O(k)

---

### ✅ **Variants / Bonus:**

* K farthest points
* K closest points in 3D or N-D
* Streaming version: keep updating heap as new points arrive

---

I can also provide a **ready-to-use C# skeleton** for this problem using `PriorityQueue` / `SortedSet`.

Do you want me to do that next?
    
*/
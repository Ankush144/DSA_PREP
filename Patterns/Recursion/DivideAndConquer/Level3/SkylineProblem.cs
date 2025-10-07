using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.DivideAndConquer.Level3
{
    internal class SkylineProblem
    {
    }
}

/*
    Here’s a detailed **problem statement** for the **Skyline Problem** using **Divide and Conquer**:

---

### **Problem: Skyline Problem (Divide & Conquer)**

**Problem Statement:**
A city skyline is formed by a collection of rectangular buildings. Each building is represented as a triplet `[left, right, height]`, where:

* `left` → x-coordinate of the left edge
* `right` → x-coordinate of the right edge
* `height` → height of the building

Given a list of buildings, return the **skyline** formed by these buildings as a list of "key points." A key point is represented as `[x, y]` and defines a **corner of the skyline**.

You must solve this using a **divide and conquer approach**.

---

### **Function Signature (C#):**

```csharp
List<int[]> GetSkyline(int[][] buildings)
```

---

### **Input:**

* `buildings` → array of buildings, each building is `[left, right, height]`

---

### **Output:**

* A list of key points `[x, y]` representing the skyline in order of **increasing x**.
* No consecutive points should have the same height.

---

### **Example 1:**

```
Input: buildings = [[2,9,10],[3,7,15],[5,12,12],[15,20,10],[19,24,8]]  
Output: [[2,10],[3,15],[7,12],[12,0],[15,10],[20,8],[24,0]]  
Explanation: The skyline formed by the buildings is represented by these key points.
```

### **Example 2:**

```
Input: buildings = [[0,2,3],[2,5,3]]  
Output: [[0,3],[5,0]]
```

---

### **Constraints:**

* 1 ≤ number of buildings ≤ 10^4
* 0 ≤ left < right ≤ 10^9
* 0 ≤ height ≤ 10^9

---

### **Hints / Approach (Divide & Conquer):**

1. **Base Case:** If there is only one building, return its skyline:

   ```
   [[left, height], [right, 0]]
   ```
2. **Divide:** Split the list of buildings into **left half** and **right half**.
3. **Conquer:** Recursively compute the skyline for left and right halves.
4. **Merge:**

   * Merge two skylines by comparing x-coordinates.
   * Keep track of **current heights** from left and right skylines.
   * Add a key point when the **height changes**.
5. Return the **merged skyline**.

---

✅ **Why this is great for D&C:**

* Classic example of **divide and conquer in computational geometry**.
* Teaches **merging two results intelligently**.
* Demonstrates **recursive thinking with complex merge logic**.

---

If you want, I can also **write the full C# divide and conquer implementation for the Skyline Problem** so you can test it directly.

Do you want me to do that?

 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DSU.Level2
{
    internal class FriendCircles
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Friend Circles (DSU / Union-Find application):**

---

## **Problem Name:** Friend Circles

### **Problem Statement:**

There are `n` students numbered from `0` to `n-1`. You are given a **friendship matrix** `M` of size `n x n` where:

* `M[i][j] = 1` if student `i` and student `j` are direct friends,
* `M[i][j] = 0` otherwise.

A **friend circle** is a group of students who are directly or indirectly friends.

* Find the **total number of friend circles**.

---

### **Example 1:**

```
Input: M = [
  [1,1,0],
  [1,1,0],
  [0,0,1]
]
Output: 2
Explanation:
- Student 0 and 1 are friends → Circle 1
- Student 2 is alone → Circle 2
```

### **Example 2:**

```
Input: M = [
  [1,1,0],
  [1,1,1],
  [0,1,1]
]
Output: 1
Explanation:
All students are directly or indirectly connected → 1 circle
```

---

### **Constraints:**

* `1 <= n <= 200`
* `M[i][j]` is `0` or `1`
* `M[i][i] = 1` for all `i`
* `M[i][j] = M[j][i]` (friendship is symmetric)

---

### **Follow-up / Hint:**

* Can be solved using **DSU / Union-Find**:

  1. Initialize `parent[i] = i` for all students.
  2. For each pair `(i,j)` where `M[i][j] = 1`, perform `Union(i,j)`.
  3. Count the number of **unique parents** → number of friend circles.

* Alternative: Use **DFS/BFS** to explore connected students.

---

✅ **Tip for Interviews:**

* Friend circles is a **classic DSU problem** for connectivity.
* Variants:

  * Dynamic addition of friendships
  * Count largest friend circle
  * Weighted friendship / trust levels

---

If you want, I can continue with **Kruskal MST using DSU** next, which is usually the last DSU-heavy topic for your **Graphs + DSU roadmap**.

Do you want me to continue?
 
*/
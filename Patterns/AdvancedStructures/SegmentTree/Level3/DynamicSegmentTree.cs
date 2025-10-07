using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.SegmentTree.Level3
{
    internal class DynamicSegmentTree
    {
    }
}
/*
    Here’s a clean **problem statement** for your `DynamicSegmentTree` class under
`Solve.Patterns.AdvancedStructures.SegmentTree.Level3` 👇

---

## 🧩 **Problem Name:** Dynamic Segment Tree

### **Problem Statement:**

Design a **Dynamic Segment Tree** to handle **large or sparse ranges** efficiently.

Your tree should support:

1. **Update(index, val):** Update the value at position `index`.
2. **Query(left, right):** Return the **sum** (or min/max) of elements in the range `[left, right]`.

> Unlike a classic Segment Tree, a **dynamic segment tree** does **not preallocate an array** for the entire range.
> Useful when the range of indices is very large (e.g., `[0, 10^9]`) but only a few updates are made.

---

### **Example 1:**

```text
Operations:
Update(2, 5)
Update(1000000, 10)
Query(0, 5) → 5
Query(0, 1000000) → 15
```

---

### **Constraints:**

* Indices can be as large as `10^9` or more.
* Number of updates/queries ≤ 10^5

---

### **Hint / Approach:**

1. Represent the segment tree using **nodes with left and right children**.
2. Create nodes **only when needed** (lazy allocation).
3. For **update**: traverse the tree, creating children if they don’t exist.
4. For **query**: recursively compute values, skipping null nodes as they represent **0/default**.

**Time Complexity:** O(log N) per query/update (N = max index)
**Space Complexity:** O(number of updates × log N)

---

### ✅ **Variants / Bonus:**

* Support **range updates** with lazy propagation.
* Dynamic segment tree for **max/min queries**.
* Solve **sparse 2D range sum problems**.

---

I can also provide a **C# skeleton** for a Dynamic Segment Tree with update and query if you want.

Do you want me to write that next?
 
*/
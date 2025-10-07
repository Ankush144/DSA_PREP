using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.SegmentTree.Level2
{
    internal class RangeUpdateLazyPropagation
    {
    }
}
/*
    Here’s a clean **problem statement** for your `RangeUpdateLazyPropagation` class under
`Solve.Patterns.AdvancedStructures.SegmentTree.Level2` 👇

---

## 🧩 **Problem Name:** Segment Tree with Range Updates (Lazy Propagation)

### **Problem Statement:**

Given an integer array `nums`, design a **Segment Tree** that can efficiently support:

1. **Range update:** Add a value `val` to all elements in a range `[l, r]`.
2. **Range query:** Compute the sum (or minimum/maximum) of elements in a range `[l, r]`.

> Use **lazy propagation** to handle range updates efficiently.

---

### **Example 1:**

```text
Input: nums = [1,3,5]
Operations:
RangeUpdate(0,1,2) → nums = [3,5,5]
RangeQuery(0,2) → 13
RangeUpdate(1,2,1) → nums = [3,6,6]
RangeQuery(0,2) → 15
```

---

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `-10^4 <= nums[i] <= 10^4`
* Number of queries ≤ 10^5

---

### **Hint / Approach:**

1. Each node stores the **sum** (or min/max) of its segment.
2. Maintain a **lazy array** to store **pending updates**.
3. For a range update:

   * If the segment is fully within the update range, update the node and mark its children as lazy.
   * Otherwise, push down any lazy updates and recurse into children.
4. For a range query:

   * Push down lazy updates first.
   * Aggregate values from children that intersect the query range.

**Time Complexity:** O(log n) per query or update
**Space Complexity:** O(n)

---

### ✅ **Variants / Bonus:**

* Range **min/max update**
* Range **assign value** instead of add
* 2D Segment Tree with lazy propagation

---

I can also provide a **ready-to-use C# skeleton** for a Segment Tree with Lazy Propagation if you want.

Do you want me to write that next?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.SegmentTree.Level1
{
    internal class RangeMinQuery
    {
    }
}
/*
    Here’s a clean **problem statement** for your `RangeMinQuery` class under
`Solve.Patterns.AdvancedStructures.SegmentTree.Level1` 👇

---

## 🧩 **Problem Name:** Range Minimum Query (RMQ)

### **Problem Statement:**

Given an integer array `nums`, design a data structure to efficiently answer **range minimum queries**.

Implement the following operations:

1. **Build(nums):** Construct a **Segment Tree** from the array `nums`.
2. **Query(left, right):** Return the **minimum element** in the interval `[left, right]`.
3. (Optional) **Update(index, val):** Update `nums[index] = val` and update the segment tree.

---

### **Example 1:**

```text
Input: nums = [1,3,2,7,9,11]
Query(1,3) → 2
Update(2,0) → nums = [1,3,0,7,9,11]
Query(1,3) → 0
```

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `-10^9 <= nums[i] <= 10^9`
* Number of queries ≤ 10^5

---

### **Hint / Approach:**

1. Build a **segment tree** where each node stores the **minimum value** in its range.
2. For **query**, traverse only the segments overlapping `[left, right]`.
3. For **update**, modify the leaf and propagate changes up.

**Time Complexity:**

* Build: O(n)
* Query: O(log n)
* Update: O(log n)

**Space Complexity:** O(n)

---

### ✅ **Variants / Bonus:**

* Range **sum query**
* Range **maximum query**
* **Lazy propagation** for range updates

---

I can also provide a **ready-to-use C# skeleton class** for Range Min Query using Segment Tree if you want.

Do you want me to do that next?
 
*/
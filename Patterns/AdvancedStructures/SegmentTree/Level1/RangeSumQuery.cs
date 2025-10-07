using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.SegmentTree.Level1
{
    internal class RangeSumQuery
    {
    }
}
/*
    Here’s a clean **problem statement** for your `RangeSumQuery` class under
`Solve.Patterns.AdvancedStructures.SegmentTree.Level1` 👇

---

## 🧩 **Problem Name:** Range Sum Query (Segment Tree)

### **Problem Statement:**

Given an integer array `nums`, design a data structure to efficiently answer **range sum queries** and support **updates**.

Implement the following operations:

1. **Build(nums):** Construct a **Segment Tree** from the array `nums`.
2. **Query(left, right):** Return the **sum of elements** in the interval `[left, right]`.
3. **Update(index, val):** Update `nums[index] = val` and update the segment tree.

---

### **Example 1:**

```text
Input: nums = [1,3,5]
Operations:
Query(0,2) → 9
Update(1,2) → nums = [1,2,5]
Query(0,2) → 8
```

---

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `-10^4 <= nums[i] <= 10^4`
* Number of queries ≤ 10^5

---

### **Hint / Approach:**

1. Build a **segment tree** where each node stores the **sum** of a subarray.
2. For **Query(left, right)**: traverse only the segments overlapping `[left, right]`.
3. For **Update(index, val)**: modify the leaf and propagate changes up.

**Time Complexity:**

* Build: O(n)
* Query: O(log n)
* Update: O(log n)

**Space Complexity:** O(n)

---

### ✅ **Variants / Bonus:**

* Range **minimum/maximum query**
* Range **XOR / product / GCD query**
* **Lazy propagation** for range updates

---

I can also provide a **ready-to-use C# skeleton class** for Range Sum Query using Segment Tree if you want.

Do you want me to write that next?
 
*/
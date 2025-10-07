using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.SegmentTree.Level1
{
    internal class BuildSegmentTree
    {
    }
}
/*
     Here’s a clean **problem statement** for your `BuildSegmentTree` class under
`Solve.Patterns.AdvancedStructures.SegmentTree.Level1` 👇

---

## 🧩 **Problem Name:** Build Segment Tree

### **Problem Statement:**

Given an integer array `nums`, build a **Segment Tree** data structure to support efficient **range queries**.

> Start by implementing a Segment Tree that can compute **range sums**.

Implement the following operations:

1. **Build(nums):** Construct the segment tree from the array `nums`.
2. **Query(left, right):** Return the **sum of elements** in the interval `[left, right]`.
3. (Optional) **Update(index, val):** Update `nums[index] = val` and modify the segment tree accordingly.

---

### **Example 1:**

```text
Input: nums = [1,3,5]
Operations:
Query(0,2) → 9
Update(1,2) → nums = [1,2,5]
Query(0,2) → 8
```

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `-10^4 <= nums[i] <= 10^4`
* Number of queries ≤ 10^5

---

### **Hint / Approach:**

1. Each node in the segment tree represents the **sum of a subarray**.
2. Tree is **binary**, with root representing the entire array.
3. For `Query`: traverse relevant segments recursively.
4. For `Update`: update the leaf and propagate changes up the tree.

**Time Complexity:**

* Build: O(n)
* Query: O(log n)
* Update: O(log n)

**Space Complexity:** O(n)

---

### ✅ **Variants / Bonus:**

* Range **minimum / maximum query**
* Range **XOR / product / GCD query**
* **Lazy propagation** for range updates

---

I can also provide a **ready-to-use C# skeleton class** for a Segment Tree if you want.

Do you want me to write that next?

*/
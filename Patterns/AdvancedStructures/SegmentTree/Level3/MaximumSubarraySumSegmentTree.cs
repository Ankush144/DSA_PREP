using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.SegmentTree.Level3
{
    internal class MaximumSubarraySumSegmentTree
    {
    }
}
/*
    Here’s a clean **problem statement** for your `MaximumSubarraySumSegmentTree` class under
`Solve.Patterns.AdvancedStructures.SegmentTree.Level3` 👇

---

## 🧩 **Problem Name:** Maximum Subarray Sum (Segment Tree)

### **Problem Statement:**

Given an integer array `nums`, design a **Segment Tree** that can efficiently answer **maximum subarray sum queries** for any range `[left, right]` and support **point updates**.

Implement the following operations:

1. **Build(nums):** Construct a segment tree where each node stores information to compute maximum subarray sums.
2. **Query(left, right):** Return the **maximum subarray sum** in the interval `[left, right]`.
3. **Update(index, val):** Update `nums[index] = val` and update the segment tree.

---

### **Example 1:**

```text
Input: nums = [1, -2, 3, 4, -1, 2]
Query(0,5) → 8   // Maximum subarray [3,4,-1,2]
Update(1,2) → nums = [1,2,3,4,-1,2]
Query(0,5) → 11  // Maximum subarray [1,2,3,4,-1,2]
```

---

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `-10^4 <= nums[i] <= 10^4`
* Number of queries ≤ 10^5

---

### **Hint / Approach:**

1. Each node should store **4 values**:

   * `totalSum` → sum of the segment
   * `prefixSum` → max sum starting at left
   * `suffixSum` → max sum ending at right
   * `maxSubarraySum` → max subarray sum in the segment
2. Combine child nodes using **merge function** to compute parent node values.
3. For **query**, recursively combine segments to get the max subarray sum.
4. For **update**, modify the leaf and propagate changes up.

**Time Complexity:**

* Build: O(n)
* Query: O(log n)
* Update: O(log n)

**Space Complexity:** O(n)

---

### ✅ **Variants / Bonus:**

* Maximum **submatrix sum** using 2D Segment Tree
* Maximum sum with **range updates** using lazy propagation

---

I can also provide a **C# skeleton** for Maximum Subarray Sum Segment Tree if you want.

Do you want me to write that next?
 
*/
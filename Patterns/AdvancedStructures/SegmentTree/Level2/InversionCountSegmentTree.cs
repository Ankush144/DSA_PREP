using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.SegmentTree.Level2
{
    internal class InversionCountSegmentTree
    {
    }
}
/*
    Here’s a clean **problem statement** for your `InversionCountSegmentTree` class under
`Solve.Patterns.AdvancedStructures.SegmentTree.Level2` 👇

---

## 🧩 **Problem Name:** Count Inversions (Segment Tree)

### **Problem Statement:**

Given an integer array `nums`, an **inversion** is a pair `(i, j)` such that `i < j` and `nums[i] > nums[j]`.

Return the **total number of inversions** in the array.

> Solve this using a **Segment Tree** for efficient counting.

---

### **Example 1:**

```text
Input: nums = [2, 4, 1, 3, 5]
Output: 3
Explanation:
Inversions are:
(2,1), (4,1), (4,3)
```

### **Example 2:**

```text
Input: nums = [5,4,3,2,1]
Output: 10
Explanation: All pairs are inversions.
```

---

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `1 <= nums[i] <= 10^5`

---

### **Hint / Approach:**

1. **Coordinate compress** the numbers to map values to tree indices.
2. Initialize a **Segment Tree** to store counts of numbers seen so far.
3. Traverse the array **from right to left**:

   * For `nums[i]`, query the tree for the **count of elements less than nums[i]** → this gives the inversions contributed by `nums[i]`.
   * Update the tree to include `nums[i]`.

**Time Complexity:** O(n log n)
**Space Complexity:** O(n)

---

### ✅ **Variants / Bonus:**

* Count **inversions modulo 10^9+7**
* **Dynamic inversion count** (supporting insertions)
* Solve using **Fenwick Tree / BIT**

---

I can also provide a **C# skeleton** using Segment Tree for inversion counting if you want.

Do you want me to do that next?
 
*/
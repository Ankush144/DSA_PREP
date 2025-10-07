using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.SegmentTree.Level2
{
    internal class CountOfSmallerAfterSelf
    {
    }
}
/*
    Here’s a clean **problem statement** for your `CountOfSmallerAfterSelf` class under
`Solve.Patterns.AdvancedStructures.SegmentTree.Level2` 👇

---

## 🧩 **Problem Name:** Count of Smaller Numbers After Self

### **Problem Statement:**

Given an integer array `nums`, return an array `counts` where `counts[i]` is the **number of elements smaller than `nums[i]` to its right**.

> Solve this using a **Segment Tree** for efficient range counting.

---

### **Example 1:**

```text
Input: nums = [5,2,6,1]
Output: [2,1,1,0]
Explanation:
- For 5 → smaller elements after it: [2,1] → count = 2
- For 2 → [1] → count = 1
- For 6 → [1] → count = 1
- For 1 → [] → count = 0
```

### **Example 2:**

```text
Input: nums = [-1, -1]
Output: [0,0]
```

---

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `-10^4 <= nums[i] <= 10^4`

---

### **Hint / Approach:**

1. Use a **Segment Tree** or **Fenwick Tree** to maintain counts of numbers seen so far.
2. **Coordinate compression** may be needed to map numbers to tree indices.
3. Traverse the array **from right to left**, and for each element:

   * Query the tree for the **count of smaller elements**
   * Update the tree to include the current element

**Time Complexity:** O(n log n)
**Space Complexity:** O(n)

---

### ✅ **Variants / Bonus:**

* Count of **larger numbers after self**
* Count **smaller or larger within a range**
* Solve with **Binary Indexed Tree / Fenwick Tree** for O(log n) updates

---

I can also provide a **C# skeleton** using Segment Tree / Fenwick Tree for this if you want.

Do you want me to do that next?
 
*/
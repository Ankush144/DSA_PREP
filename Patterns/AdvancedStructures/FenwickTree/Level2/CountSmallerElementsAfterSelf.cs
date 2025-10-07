using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.FenwickTree.Level2
{
    internal class CountSmallerElementsAfterSelf
    {
    }
}
/*
    Here’s a clean **interview-style problem statement** for your `CountSmallerElementsAfterSelf` class under
`Solve.Patterns.AdvancedStructures.FenwickTree.Level2` 👇

---

## 🧩 **Problem Name:** Count of Smaller Elements After Self

### **Problem Statement:**

You are given an integer array `nums` of size `n`.
For each element `nums[i]`, compute the **number of elements to its right that are smaller than `nums[i]`**.

Return the answer as an array of the same length.

> Solve this efficiently using a **Fenwick Tree (Binary Indexed Tree)** or **Segment Tree**.

---

### **Example 1:**

```text
Input: nums = [5, 2, 6, 1]
Output: [2, 1, 1, 0]
Explanation:
- For 5, smaller elements after it: [2, 1] → count = 2
- For 2, smaller elements after it: [1] → count = 1
- For 6, smaller elements after it: [1] → count = 1
- For 1, smaller elements after it: [] → count = 0
```

### **Example 2:**

```text
Input: nums = [3, 4, 9, 6, 1]
Output: [1, 1, 2, 1, 0]
```

---

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `-10^4 <= nums[i] <= 10^4`

---

### **Hint / Approach:**

1. **Discretize the array**: Map values to a smaller range `[1, N]` to use with BIT.
2. **Traverse from right to left**:

   * For each element, query the BIT for **count of elements smaller than current**.
   * Update the BIT to include the current element.
3. Fenwick Tree ensures both query and update run in **O(log n)**.

**Time Complexity:** O(n log n)
**Space Complexity:** O(n)

---

### ✅ **Bonus / Variants:**

* Count **greater elements after self**
* Count **smaller elements before self**
* Count **inversions** in an array (classic use-case of BIT)

---

I can also provide a **ready-to-use C# Fenwick Tree skeleton** for this problem, including discretization and updates.

Do you want me to do that?
 
*/
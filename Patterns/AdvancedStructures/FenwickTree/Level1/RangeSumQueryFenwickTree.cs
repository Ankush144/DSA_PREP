using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.FenwickTree.Level1
{
    internal class RangeSumQueryFenwickTree
    {
    }
}
/*
    Perfect — that’s the natural next step after `PrefixSumFenwickTree`.
Here’s the **problem statement** tailored for your `RangeSumQueryFenwickTree` class 👇

---

## 🧩 **Problem Name:** Range Sum Queries using Fenwick Tree (BIT)

### **Problem Statement:**

You are given an integer array `nums` of size `n`.
Your task is to efficiently answer **multiple range sum queries** of the form:

> Given two integers `left` and `right`, return the sum of all elements in the range `[left, right]`.

Additionally, you must support **point updates**, where a single element’s value in the array can change.

Both **queries** and **updates** should run in **O(log n)** time using a **Fenwick Tree**.

---

### **Example:**

```text
Input:
nums = [1, 3, 5, 7, 9, 11]

Queries:
RangeSum(1, 3) → 9      // 1 + 3 + 5
Update(2, 6)            // nums = [1, 6, 5, 7, 9, 11]
RangeSum(1, 3) → 12     // 1 + 6 + 5
RangeSum(3, 6) → 32     // 5 + 7 + 9 + 11
```

---

### **Expected Time Complexity:**

* **Build:** `O(n log n)`
* **Update:** `O(log n)`
* **Query (RangeSum):** `O(log n)`

---

### **Constraints:**

* `1 <= n <= 10^5`
* `-10^4 <= nums[i] <= 10^4`
* Up to `10^5` queries and updates

---

### **Hint / Approach:**

* A **Fenwick Tree (Binary Indexed Tree)** efficiently maintains prefix sums.
* Use:

  ```
  PrefixSum(index) = sum from 1 to index
  RangeSum(l, r) = PrefixSum(r) - PrefixSum(l - 1)
  ```
* Updates propagate changes up the tree using:

  ```
  index += (index & -index)
  ```

---

### ✅ **Bonus Variant Ideas:**

* **2D Range Sum Queries** using a 2D Fenwick Tree
* **Range Updates + Range Queries** version using dual BITs
* Compare this approach with a **Segment Tree** version

---

Would you like me to give the **C# implementation** for this `RangeSumQueryFenwickTree` class next (with build, update, prefix, and range methods)?

 */
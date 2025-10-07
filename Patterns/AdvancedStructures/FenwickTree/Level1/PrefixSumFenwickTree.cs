using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.FenwickTree.Level1
{
    internal class PrefixSumFenwickTree
    {
    }
}
/*
    Here’s a clean, interview-style **problem statement** for your class
`PrefixSumFenwickTree` under
`Solve.Patterns.AdvancedStructures.FenwickTree.Level1` 👇

---

## 🧩 **Problem Name:** Prefix Sum Queries using Fenwick Tree (Binary Indexed Tree)

### **Problem Statement:**

You are given an array of integers `nums` (1-indexed for simplicity).
You need to design a **data structure** that efficiently supports:

1. **Update(index, value):** Update the value of `nums[index]` to a new value.
2. **PrefixSum(index):** Compute the sum of all elements from index `1` to `index`.
3. **RangeSum(left, right):** Compute the sum of elements between indices `left` and `right`.

Implement this efficiently using a **Fenwick Tree (Binary Indexed Tree)**
— with both **query** and **update** operations in `O(log n)` time.

---

### **Example:**

```text
Input:
nums = [1, 2, 3, 4, 5]

Operations:
PrefixSum(3) → 6          // 1 + 2 + 3
Update(2, 5)              // nums becomes [1, 5, 3, 4, 5]
PrefixSum(3) → 9          // 1 + 5 + 3
RangeSum(2, 5) → 17       // 5 + 3 + 4 + 5
```

---

### **Expected Complexity:**

* **Build:** `O(n log n)`
* **Update:** `O(log n)`
* **PrefixSum / RangeSum:** `O(log n)`
* **Space:** `O(n)`

---

### **Constraints:**

* `1 <= n <= 10^5`
* `-10^4 <= nums[i] <= 10^4`
* Multiple queries and updates (up to `10^5`)

---

### **Hint / Approach:**

* The Fenwick Tree (BIT) stores partial sums for efficient prefix computations.
* The **LSB (Least Significant Bit)** trick helps jump between parent-child nodes:

  ```
  parent = index + (index & -index)
  previous = index - (index & -index)
  ```
* RangeSum(l, r) = PrefixSum(r) – PrefixSum(l-1)

---

### ✅ **Bonus Variants to Try Later:**

* Range updates + point queries version of BIT
* 2D Fenwick Tree for matrix sums

---

Would you like me to also give you a **C# skeleton implementation** of this problem (Fenwick Tree class + example usage)?
 
*/
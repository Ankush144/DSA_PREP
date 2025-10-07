using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.FenwickTree.Level2
{
    internal class KthSmallestNumberInStream
    {
    }
}
/*
    Here’s a clear **problem statement** for your `KthSmallestNumberInStream` class under
`Solve.Patterns.AdvancedStructures.FenwickTree.Level2` 👇

---

## 🧩 **Problem Name:** K-th Smallest Number in a Stream

### **Problem Statement:**

You are given a **stream of integers**, and you need to design a data structure that efficiently supports two operations:

1. **Add(num):** Add a number `num` to the stream.
2. **KthSmallest(k):** Return the k-th smallest number among all elements added so far.

> Solve this efficiently using a **Fenwick Tree (Binary Indexed Tree)** or other advanced structures.

---

### **Example 1:**

```text
Stream: [5, 3, 8, 2, 7]
Operations:
Add(5)
Add(3)
KthSmallest(1) → 3
Add(8)
KthSmallest(2) → 5
Add(2)
KthSmallest(3) → 5
```

---

### **Constraints:**

* `1 <= num <= 10^5` (or adapt depending on problem scale)
* Multiple `Add` and `KthSmallest` queries (up to 10^5)

---

### **Hint / Approach:**

1. **Discretize the values** if numbers are large.
2. Maintain a **frequency BIT** where `bit[i]` stores how many times value `i` has appeared.
3. To get **k-th smallest**:

   * Use a **binary search on BIT**: sum(bit[1..mid]) ≥ k
4. Each Add → O(log N), each KthSmallest → O(log N * log N) if binary search on BIT.

---

### ✅ **Variants / Related Problems:**

* Find k-th largest in a stream
* Count of elements smaller than X in a stream
* Median from a data stream (using BIT or heap)

---

I can also write a **ready-to-use C# skeleton class** with Add and KthSmallest methods using Fenwick Tree if you want.

Do you want me to do that next?
 
*/
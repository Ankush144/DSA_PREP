using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Trie.Level3
{
    internal class MaximumXOROfTwoNumbers
    {
    }
}
/*
    Here’s a clean **problem statement** for your `MaximumXOROfTwoNumbers` class under
`Solve.Patterns.AdvancedStructures.Trie.Level3` 👇

---

## 🧩 **Problem Name:** Maximum XOR of Two Numbers (Trie)

### **Problem Statement:**

Given an array of integers `nums`, find the **maximum XOR** value of any two numbers in the array.

You are required to implement an efficient solution using a **binary Trie**.

---

### **Example 1:**

```text
Input: nums = [3, 10, 5, 25, 2, 8]
Output: 28
Explanation: 5 ^ 25 = 28
```

### **Example 2:**

```text
Input: nums = [0, 1, 2, 3, 4]
Output: 7
Explanation: 3 ^ 4 = 7
```

---

### **Constraints:**

* `1 <= nums.length <= 10^5`
* `0 <= nums[i] <= 10^9`

---

### **Hint / Approach:**

1. Build a **binary Trie** representing the bits of all numbers (e.g., 31 bits for 32-bit integers).
2. For each number in `nums`, traverse the Trie to find a number that maximizes XOR:

   * At each bit position, try to take the **opposite bit** (1 → 0, 0 → 1) to maximize XOR.
3. Keep track of the maximum XOR encountered.

**Time Complexity:** O(N × log M) where M is the maximum number size (e.g., 2^31)
**Space Complexity:** O(N × log M)

---

### ✅ **Variants / Bonus:**

* Maximum XOR of **subarrays**.
* Maximum XOR with **constraints**, e.g., numbers ≤ k.
* Support **online queries** where numbers are added incrementally.

---

I can also provide a **C# Trie-based skeleton** for solving Maximum XOR if you want.

Do you want me to do that next?
 
*/
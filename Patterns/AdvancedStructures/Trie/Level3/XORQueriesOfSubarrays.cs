using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Trie.Level3
{
    internal class XORQueriesOfSubarrays
    {
    }
}
/*
Here’s a clean **problem statement** for your `XORQueriesOfSubarrays` class under
`Solve.Patterns.AdvancedStructures.Trie.Level3` 👇

---

## 🧩 **Problem Name:** XOR Queries of Subarrays (Trie / Prefix XOR)

### **Problem Statement:**

You are given an integer array `nums` and a list of queries `queries`. Each query is of the form `[L, R]` and asks for the **XOR of the subarray** `nums[L..R]` (inclusive).

Return an array of results for all queries.

> This can be efficiently solved using **prefix XOR** or a **Trie for range XOR queries**.

---

### **Example 1:**

```text
Input: nums = [1,3,4,8], queries = [[0,1],[1,2],[0,3],[3,3]]
Output: [2,7,14,8]
Explanation:  
- nums[0..1] → 1 ^ 3 = 2  
- nums[1..2] → 3 ^ 4 = 7  
- nums[0..3] → 1 ^ 3 ^ 4 ^ 8 = 14  
- nums[3..3] → 8
```

---

### **Example 2:**

```text
Input: nums = [4,8,2,10], queries = [[2,3],[1,3],[0,0],[0,3]]
Output: [8,0,4,4]
```

---

### **Constraints:**

* `1 <= nums.length <= 3 * 10^4`
* `1 <= queries.length <= 3 * 10^4`
* `0 <= nums[i] <= 10^9`
* `0 <= L <= R < nums.length`

---

### **Hint / Approach:**

**Option 1: Prefix XOR**

1. Compute `prefixXOR[i] = nums[0] ^ nums[1] ^ ... ^ nums[i]`.
2. XOR of subarray `[L..R] = prefixXOR[R] ^ prefixXOR[L-1]` (handle L = 0 separately).

**Option 2: XOR Trie (for max XOR queries or online queries)**

1. Build a **binary Trie** of prefix XORs.
2. For each query, traverse the Trie to compute XOR with desired range efficiently.

**Time Complexity:**

* Prefix XOR: O(N + Q) where Q = number of queries
* Trie-based: O(N × log M + Q × log M), M = max element value

**Space Complexity:**

* Prefix XOR: O(N)
* Trie-based: O(N × log M)

---

### ✅ **Variants / Bonus:**

* Maximum XOR of subarrays for each query
* Online insertion of numbers and XOR queries
* XOR queries with additional constraints (e.g., only numbers ≤ k)

---

I can provide a **C# implementation skeleton using prefix XOR / Trie** if you want.

Do you want me to do that next?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level3
{
    public class PalindromePartitioning
    {
    }
}
/*
    Here’s a detailed **problem statement** for **Palindrome Partitioning** using **Backtracking / Recursion**:

---

### **Problem: Palindrome Partitioning**

**Problem Statement:**
Given a string `s`, partition it such that **every substring of the partition is a palindrome**.

Return **all possible palindrome partitionings** of `s`.

---

### **Function Signature (C#):**

```csharp
List<List<string>> Partition(string s);
```

---

### **Input:**

* `s` → a string of length `n` (1 ≤ n ≤ 16)

---

### **Output:**

* List of all possible partitions, where each partition is a list of substrings that are **palindromes**.

---

### **Example 1:**

```
Input: s = "aab"
Output: [["a","a","b"], ["aa","b"]]
Explanation:
- "a","a","b" → all single letters are palindromes
- "aa","b" → "aa" is palindrome and "b" is palindrome
```

### **Example 2:**

```
Input: s = "a"
Output: [["a"]]
```

---

### **Hints / Approach (Backtracking):**

1. **Recursive Backtracking Template:**

   * Keep a **current partition list**.
   * At each step, try to partition the string from index `start` to `end`.
   * If the substring `s[start..end]` is a palindrome:

     * Add it to the current partition.
     * Recurse for the remaining substring.
     * Backtrack by removing the last added substring.

2. **Base Case:**

   * If `start` reaches the end of the string, add the current partition to the results.

3. **Palindrome Check Optimization:**

   * Precompute a **2D boolean table** to store whether `s[i..j]` is a palindrome (optional for speed).
   * Or check dynamically with a helper function.

---

### **Why this is great for Backtracking:**

* Classic **partitioning + constraint satisfaction problem**.
* Teaches **decision making at each index**: whether to split or not.
* Foundation for **substring generation, combinatorial problems, and dynamic programming with backtracking**.

---

If you want, I can **write the full C# backtracking implementation for Palindrome Partitioning**, optimized with a palindrome helper function.

Do you want me to do that?
 
*/
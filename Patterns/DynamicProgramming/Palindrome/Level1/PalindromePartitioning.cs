using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Palindrome.Level1
{
    internal class PalindromePartitioning
    {
    }
}
/*
    Here’s a clear **problem statement** for your `PalindromePartitioning` class in **Dynamic Programming → Palindrome → Level 1**:

---

## **Problem Name:** Palindrome Partitioning

### **Problem Statement:**

Given a string `s`, partition `s` such that every substring of the partition is a **palindrome**.

* Return **all possible palindrome partitionings** of `s`.

> This is a **classic backtracking + DP problem**. You can also optimize using **palindrome precomputation**.

---

### **Example 1:**

```
Input: s = "aab"
Output: [["a","a","b"], ["aa","b"]]
Explanation:
- Two ways to partition into palindromes
```

### **Example 2:**

```
Input: s = "a"
Output: [["a"]]
```

---

### **Constraints:**

* `1 <= s.length <= 16`
* `s` consists of lowercase English letters

---

### **Hint / Approach:**

1. **Precompute palindrome table** `isPalindrome[i][j]` for all substrings
2. **Backtracking / DFS:**

   ```
   dfs(start):
       if start == s.length:
           add current partition to result
       for end in start..n-1:
           if isPalindrome[start][end]:
               add s[start..end] to path
               dfs(end+1)
               remove last added substring
   ```
3. Optionally use **DP to store subproblem results** for efficiency.

---

✅ **Tip for Interviews:**

* Teaches **palindrome recognition + backtracking / interval DP**
* Variants include:

  * Minimum cuts to partition palindrome
  * Count total palindrome partitions
  * Longest palindromic substring partition

---

I can also **write a ready-to-use C# skeleton** for `PalindromePartitioning` with **palindrome precomputation and DFS**, ready for practice.

Do you want me to do that?
 
*/
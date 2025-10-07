using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Palindrome.Level2
{
    internal class MinimumCutsForPalindromePartitioning
    {
    }
}
/*
     Here’s a clear **problem statement** for your `MinimumCutsForPalindromePartitioning` class in **Dynamic Programming → Palindrome → Level 2**:

---

## **Problem Name:** Minimum Cuts for Palindrome Partitioning

### **Problem Statement:**

Given a string `s`, partition `s` such that **every substring of the partition is a palindrome**, and **minimize the number of cuts** needed.

* Return the **minimum number of cuts** required to achieve a palindrome partitioning.

---

### **Example 1:**

```
Input: s = "aab"
Output: 1
Explanation:
- The palindrome partitioning ["aa","b"] requires 1 cut.
```

### **Example 2:**

```
Input: s = "a"
Output: 0
Explanation:
- Already a palindrome, no cuts needed.
```

### **Example 3:**

```
Input: s = "ab"
Output: 1
Explanation:
- Partition into ["a","b"] requires 1 cut.
```

---

### **Constraints:**

* `1 <= s.length <= 2000`
* `s` consists of lowercase English letters

---

### **Hint / Approach:**

1. **Precompute palindrome substrings:**

   * `isPalindrome[i][j] = true` if `s[i..j]` is palindrome
2. **Define DP state:**

   ```
   dp[i] = minimum cuts needed for substring s[0..i]
   ```
3. **Recurrence:**

   ```
   if isPalindrome[0][i]:
       dp[i] = 0
   else:
       dp[i] = min(dp[j] + 1) for all j < i where isPalindrome[j+1][i]
   ```
4. Solve **bottom-up**, optionally **top-down with memoization**

---

✅ **Tip for Interviews:**

* Teaches **interval DP + palindrome recognition**
* Variants include:

  * Count palindrome partitions
  * Minimum insertions to make string palindrome
  * Longest palindromic subsequence

---

I can also **write a ready-to-use C# DP skeleton** for `MinimumCutsForPalindromePartitioning`, including **palindrome precomputation and DP**, ready for practice.

Do you want me to do that?

*/
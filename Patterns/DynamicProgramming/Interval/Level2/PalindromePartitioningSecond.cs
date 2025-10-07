using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Interval.Level2
{
    internal class PalindromePartitioningSecond
    {
    }
}
/*
    Here’s a clear **problem statement** for your `PalindromePartitioningSecond` class in **Interval DP / Level 2–3**:

---

## **Problem Name:** Palindrome Partitioning (Second Variant)

### **Problem Statement:**

Given a string `s`, partition `s` such that every substring of the partition is a **palindrome**.

* Return the **minimum number of cuts** needed to partition the string so that every substring is a palindrome.

> This is a **classic interval DP problem** where you find optimal cuts based on subintervals.

---

### **Example 1:**

```
Input: s = "aab"
Output: 1
Explanation:
- Partition: ["aa","b"]
- Minimum cuts = 1
```

### **Example 2:**

```
Input: s = "a"
Output: 0
Explanation:
- Single character is already a palindrome
```

### **Example 3:**

```
Input: s = "abccba"
Output: 0
Explanation:
- The whole string is a palindrome, no cuts needed
```

---

### **Constraints:**

* `1 <= s.length <= 2000`
* `s` consists of lowercase English letters

---

### **Hint / Approach:**

1. **Precompute palindrome table:**

   ```
   isPalindrome[i][j] = true if s[i..j] is palindrome
   ```
2. **Interval DP:**

   ```
   dp[i][j] = minimum cuts to partition s[i..j]
   ```
3. **Recurrence:**

   ```
   dp[i][j] = 0 if s[i..j] is palindrome
   dp[i][j] = min(dp[i][k] + 1 + dp[k+1][j]) for i <= k < j otherwise
   ```
4. Optimize using **memoization** or **bottom-up DP**.

---

✅ **Tip for Interviews:**

* Teaches **interval DP with string subproblems**.
* Variants include:

  * Count all palindrome partitions
  * Minimum cuts with additional constraints
  * Palindrome partitioning with maximum length substring

---

I can also **write a ready-to-use C# DP skeleton** for `PalindromePartitioningSecond` using **precomputed palindrome table and interval DP**, ready for practice.

Do you want me to do that?
 
*/
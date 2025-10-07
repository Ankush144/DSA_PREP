using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Palindrome.Level1
{
    internal class LongestPalindromicSubsequence
    {
    }
}
/*
     Here’s a clear **problem statement** for your `LongestPalindromicSubsequence` class in **Dynamic Programming → Palindrome → Level 1**:

---

## **Problem Name:** Longest Palindromic Subsequence (LPS)

### **Problem Statement:**

Given a string `s`, find the **length of the longest subsequence** of `s` which is a **palindrome**.

* A **subsequence** is a sequence that can be derived from `s` by **deleting some or no characters** without changing the order of the remaining characters.

---

### **Example 1:**

```
Input: s = "bbbab"
Output: 4
Explanation: 
- One possible longest palindromic subsequence is "bbbb"
```

### **Example 2:**

```
Input: s = "cbbd"
Output: 2
Explanation:
- One possible longest palindromic subsequence is "bb"
```

---

### **Constraints:**

* `1 <= s.length <= 1000`
* `s` consists of lowercase English letters

---

### **Hint / Approach:**

1. **Define DP state:**

   ```
   dp[i][j] = length of longest palindromic subsequence in s[i..j]
   ```
2. **Recurrence:**

   ```
   if s[i] == s[j]:
       dp[i][j] = dp[i+1][j-1] + 2
   else:
       dp[i][j] = max(dp[i+1][j], dp[i][j-1])
   ```
3. Solve **bottom-up** or **top-down with memoization**.
4. **Space optimization:** Only two rows needed if bottom-up.

---

✅ **Tip for Interviews:**

* Teaches **palindrome DP on subsequences**
* Variants include:

  * Minimum insertions to make palindrome
  * Longest palindromic substring (different DP approach)
  * Count of palindromic subsequences

---

I can also **write a ready-to-use C# DP skeleton** for `LongestPalindromicSubsequence`, ready for implementation.

Do you want me to do that?

*/
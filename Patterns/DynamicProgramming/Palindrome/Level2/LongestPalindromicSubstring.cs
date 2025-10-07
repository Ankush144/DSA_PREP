using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Palindrome.Level2
{
    internal class LongestPalindromicSubstring
    {
    }
}
/*
Here’s a clear **problem statement** for your `LongestPalindromicSubstring` class in **Dynamic Programming → Palindrome → Level 2**:

---

## **Problem Name:** Longest Palindromic Substring

### **Problem Statement:**

Given a string `s`, find the **longest contiguous substring** of `s` which is a **palindrome**.

* A **substring** is a contiguous sequence of characters within the string.
* Return **any one longest palindromic substring** if there are multiple solutions.

---

### **Example 1:**

```
Input: s = "babad"
Output: "bab" or "aba"
Explanation:
- Both "bab" and "aba" are valid longest palindromic substrings
```

### **Example 2:**

```
Input: s = "cbbd"
Output: "bb"
```

---

### **Constraints:**

* `1 <= s.length <= 1000`
* `s` consists of lowercase English letters

---

### **Hint / Approach:**

1. **Dynamic Programming approach:**

   ```
   dp[i][j] = true if s[i..j] is a palindrome
   ```

2. **Recurrence:**

   ```
   dp[i][i] = true
   dp[i][i+1] = (s[i] == s[i+1])
   dp[i][j] = (s[i] == s[j]) && dp[i+1][j-1]  for j > i+1
   ```

3. Track **maximum length** and **start index**.

4. **Alternative approach (expand around center):**

   * For each character and each pair of adjacent characters, expand left and right to find palindromes
   * Time Complexity: O(n²), Space Complexity: O(1)

---

✅ **Tip for Interviews:**

* Teaches **palindrome DP on substrings**
* Variants include:

  * Count palindromic substrings
  * Minimum insertions to make string palindrome
  * Longest palindromic subsequence

---

I can also **write a ready-to-use C# DP or expand-around-center skeleton** for `LongestPalindromicSubstring`, ready for practice.

Do you want me to do that?
 
*/
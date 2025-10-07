using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Palindrome.Level1
{
    internal class PalindromeSubstring
    {
    }
}
/*
    Here’s a clear **problem statement** for your `PalindromeSubstring` class in **Dynamic Programming → Palindrome → Level 1**:

---

## **Problem Name:** Palindrome Substring

### **Problem Statement:**

Given a string `s`, find the **length of the longest palindromic substring** in `s`.

* A **substring** is a contiguous sequence of characters within the string.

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
Explanation:
- Longest palindromic substring is "bb"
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
3. Track **maximum length** and corresponding **start index**.
4. **Time Complexity:** O(n²), **Space Complexity:** O(n²) (can optimize to O(n) using expand-around-center)

---

✅ **Tip for Interviews:**

* Teaches **palindrome DP on substrings**
* Variants include:

  * Count all palindromic substrings
  * Minimum insertions to make string palindrome
  * Longest palindromic subsequence (different DP approach)

---

I can also **write a ready-to-use C# DP skeleton** for `PalindromeSubstring`, including **expand-around-center** or **DP solution**, ready for practice.

Do you want me to do that?
 
*/
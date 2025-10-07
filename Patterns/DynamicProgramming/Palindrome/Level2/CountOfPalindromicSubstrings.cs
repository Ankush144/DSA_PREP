using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Palindrome.Level2
{
    internal class CountOfPalindromicSubstrings
    {
    }
}
/*
    Here’s a clear **problem statement** for your `CountOfPalindromicSubstrings` class in **Dynamic Programming → Palindrome → Level 2**:

---

## **Problem Name:** Count of Palindromic Substrings

### **Problem Statement:**

Given a string `s`, return the **total number of palindromic substrings** in `s`.

* A **substring** is a contiguous sequence of characters within the string.
* Substrings with different start or end indices are counted separately, even if they consist of the same characters.

---

### **Example 1:**

```
Input: s = "abc"
Output: 3
Explanation:
- Palindromic substrings: "a", "b", "c"
```

### **Example 2:**

```
Input: s = "aaa"
Output: 6
Explanation:
- Palindromic substrings: "a", "a", "a", "aa", "aa", "aaa"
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

3. Count all `dp[i][j] = true`.

4. **Alternative approach (expand around center):**

   * For each character and each pair of adjacent characters, **expand left and right** to count palindromes.
   * Time Complexity: O(n²), Space Complexity: O(1)

---

✅ **Tip for Interviews:**

* Teaches **palindrome DP + counting substrings**
* Variants include:

  * Longest palindromic substring
  * Minimum cuts for palindrome partitioning
  * Count distinct palindromic substrings

---

I can also **write a ready-to-use C# solution skeleton** for `CountOfPalindromicSubstrings` using **DP or expand-around-center**, ready for implementation.

Do you want me to do that?
 
*/
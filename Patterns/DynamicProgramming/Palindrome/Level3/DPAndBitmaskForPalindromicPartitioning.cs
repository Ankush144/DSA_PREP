using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Palindrome.Level3
{
    internal class DPAndBitmaskForPalindromicPartitioning
    {
    }
}
/*
Here’s a clear **problem statement** for your `DPAndBitmaskForPalindromicPartitioning` class in **Dynamic Programming → Palindrome → Level 3**:

---

## **Problem Name:** DP + Bitmask for Palindromic Partitioning

### **Problem Statement:**

Given a string `s` of length `n` (`n ≤ 20`), find **all ways to partition the string into palindromic substrings**.

* Use **bitmasking** to represent the **positions of cuts**.
* Optionally, **count the number of valid partitions** or **compute minimum cuts** using DP + bitmask.

> This is useful when `n` is small and you want to **enumerate all subsets of cut positions** efficiently.

---

### **Example 1:**

```
Input: s = "aab"
Output: [["a","a","b"], ["aa","b"]]
Explanation:
- All partitions with palindromic substrings.
```

### **Example 2:**

```
Input: s = "abc"
Output: [["a","b","c"]]
```

---

### **Constraints:**

* `1 <= s.length <= 20`
* `s` consists of lowercase English letters

---

### **Hint / Approach:**

1. **Represent cut positions using a bitmask:**

   * For string of length `n`, use `n-1` bits to represent cuts between characters
2. **Precompute palindrome table:**

   ```
   isPalindrome[i][j] = true if s[i..j] is palindrome
   ```
3. **Enumerate all bitmasks** representing cuts:

   * For each bitmask, check if all resulting substrings are palindromes
   * Count or store valid partitions
4. **DP + bitmask variant:**

   * `dp[mask] = minimum cuts / number of partitions for mask`
   * Use transitions by adding a new palindrome substring

---

✅ **Tip for Interviews:**

* Teaches **DP + bitmask on string intervals**
* Variants include:

  * Count partitions
  * Minimum cuts
  * Enumerate all palindromic partitions

---

I can also **write a ready-to-use C# DP + bitmask skeleton** for `DPAndBitmaskForPalindromicPartitioning`, showing both **counting** and **enumeration** methods.

Do you want me to do that?
 
*/
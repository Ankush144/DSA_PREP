using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Fibonacci.Level2
{
    internal class DecodeWays
    {
    }
}
/*
    Here’s a clear **problem statement** for your `DecodeWays` class in **Fibonacci / Level 2 DP**:

---

## **Problem Name:** Decode Ways

### **Problem Statement:**

A message containing letters from `A-Z` is encoded into numbers using the mapping:

```
'A' → 1, 'B' → 2, ..., 'Z' → 26
```

Given a string `s` containing only digits, **return the total number of ways** to decode it.

* **Note:** `'0'` cannot be mapped directly; it must be part of `"10"` or `"20"`.

---

### **Example 1:**

```
Input: s = "12"
Output: 2
Explanation: "12" can be decoded as:
- "AB" (1 2)
- "L"  (12)
```

### **Example 2:**

```
Input: s = "226"
Output: 3
Explanation: "226" can be decoded as:
- "BZ" (2 26)
- "VF" (22 6)
- "BBF" (2 2 6)
```

### **Example 3:**

```
Input: s = "06"
Output: 0
Explanation: No valid decoding starts with '0'
```

---

### **Constraints:**

* `1 <= s.length <= 100`
* `s` contains only digits `'0'–'9'`

---

### **Hint / Approach:**

* This is a **Fibonacci-like DP problem with constraints**.

* **Recurrence:**

  ```
  dp[i] = dp[i-1]  if s[i] is valid (1–9)
        + dp[i-2]  if s[i-1..i] is valid (10–26)
  ```

  * `dp[i]` = number of ways to decode substring of length i

* **Base case:** `dp[0] = 1`

* Can be solved **top-down** (recursion + memo) or **bottom-up** (iterative DP)

* Space can be optimized to **O(1)** using two variables

---

✅ **Tip for Interviews:**

* This problem teaches **Fibonacci pattern with conditional transitions**.
* Variants include:

  * Decoding with different alphabets
  * Adding wildcard characters `'*'`

---

If you want, I can **write a ready-to-use C# DP solution skeleton** for `DecodeWays` using **O(1) space**, so you can start practicing immediately.

Do you want me to do that?
 
*/
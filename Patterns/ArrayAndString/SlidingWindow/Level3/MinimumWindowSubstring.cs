using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level3
{
    internal class MinimumWindowSubstring
    {
    }
}

/*
    Here’s a clear **problem statement** for your `MinimumWindowSubstring` class in **Arrays & Strings → Sliding Window → Level 3**:

---

## **Problem Name:** Minimum Window Substring

### **Problem Statement:**

Given two strings `s` and `t`, find the **smallest substring** in `s` that contains **all the characters of `t`** (including duplicates).

* If there is no such substring, return an empty string `""`.
* If there are multiple minimum-length substrings, return any one.

---

### **Example 1:**

```
Input: s = "ADOBECODEBANC", t = "ABC"
Output: "BANC"
Explanation:
- "BANC" is the smallest substring containing 'A', 'B', 'C'.
```

### **Example 2:**

```
Input: s = "a", t = "a"
Output: "a"
```

### **Example 3:**

```
Input: s = "a", t = "aa"
Output: ""
Explanation:
- s does not contain two 'a's, so no valid window exists.
```

---

### **Constraints:**

* `1 <= s.length, t.length <= 10^5`
* `s` and `t` consist of uppercase and lowercase English letters

---

### **Hint / Approach:**

1. Use **sliding window + two pointers**
2. Maintain a **frequency map** for `t` and a **window frequency map**
3. Expand the right pointer until the window contains all characters of `t`
4. Shrink the left pointer to minimize the window while still containing all characters
5. Track **minimum window length** and starting index

* **Time Complexity:** O(n + m)
* **Space Complexity:** O(|t|)

---

✅ **Tip for Interviews:**

* Classic **sliding window + hashmap problem**
* Variants include:

  * Minimum window containing all unique characters
  * Longest substring with at most k distinct characters
  * Subarrays with sum / product constraints

---

I can also **write a ready-to-use C# sliding window skeleton** for `MinimumWindowSubstring` that you can implement directly.

Do you want me to do that?
 
*/
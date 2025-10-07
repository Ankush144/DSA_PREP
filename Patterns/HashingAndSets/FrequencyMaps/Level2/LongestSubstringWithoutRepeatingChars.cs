using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.FrequencyMaps.Level2
{
    public class LongestSubstringWithoutRepeatingChars
    {
    }
}

/*
    Here’s a clear **problem statement** for `LongestSubstringWithoutRepeatingChars.cs`:

---

### **Problem: Longest Substring Without Repeating Characters**

**Difficulty:** Medium
**Pattern:** Hashing → Frequency Maps / Sliding Window

---

#### **Problem Statement:**

Given a string `s`, find the **length of the longest substring** that contains **no repeating characters**.

---

#### **Example 1:**

Input:

```csharp
string s = "abcabcbb";
```

Output:

```
3
```

Explanation: The longest substring without repeating characters is `"abc"`, with length `3`.

---

#### **Example 2:**

Input:

```csharp
string s = "bbbbb";
```

Output:

```
1
```

Explanation: The longest substring without repeating characters is `"b"`, with length `1`.

---

#### **Example 3:**

Input:

```csharp
string s = "pwwkew";
```

Output:

```
3
```

Explanation: The longest substring without repeating characters is `"wke"`, with length `3`. Note that `"pwke"` is **not a substring** because the characters are not contiguous.

---

#### **Constraints:**

1. `0 <= s.Length <= 10^5`
2. `s` consists of English letters, digits, symbols, and spaces.

---

#### **Follow-up / Variations:**

* Return the **actual substring** instead of just its length.
* Solve it using a **sliding window with a HashSet**.
* Optimize for **constant space** if only lowercase letters are used.

---

If you want, I can also **draft a ready-to-use C# template/solution** for this problem that you can place directly in `LongestSubstringWithoutRepeatingChars.cs`.

Do you want me to do that?
 
*/
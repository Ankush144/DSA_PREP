using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Uniqueness.Level2
{
    public class LongestUniqueSubstring
    {
    }
}

/*
     Here’s a complete **problem statement** for `LongestUniqueSubstring.cs`:

---

### **Problem: Longest Substring with All Unique Characters**

**Difficulty:** Medium
**Pattern:** Hashing → Sets / Sliding Window / Strings

---

#### **Problem Statement:**

Given a string `s`, find the **length of the longest substring** that contains **all unique characters** (no character repeats).

Return the length of this substring.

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

Explanation: The longest substring with all unique characters is `"abc"`, length = 3.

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

Explanation: The longest substring with all unique characters is `"b"`, length = 1.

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

Explanation: The longest substring with all unique characters is `"wke"`. Note that `"pwke"` is not contiguous.

---

#### **Constraints:**

1. `0 <= s.Length <= 10^5`
2. `s` consists of English letters, digits, symbols, and spaces.

---

#### **Hints / Approach:**

* Use **sliding window + HashSet**:

  1. Maintain a window of unique characters `[left, right]`.
  2. Expand the right pointer; if a duplicate is found, move the left pointer until the window contains unique characters again.
  3. Track the **maximum window size**.
* Time complexity: **O(n)**
* Space complexity: **O(n)**

---

If you want, I can also **draft a ready-to-use C# template/solution** for `LongestUniqueSubstring.cs` using **sliding window + HashSet**, ready to paste into your repo.

Do you want me to do that?

*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Uniqueness.Level3
{
    public class MinimumWindowSubstring
    {
    }
}

/*
     Here’s a complete **problem statement** for `MinimumWindowSubstring.cs`:

---

### **Problem: Minimum Window Substring**

**Difficulty:** Hard
**Pattern:** Hashing → Frequency Maps / Sliding Window / Strings

---

#### **Problem Statement:**

Given two strings `s` and `t`, find the **minimum window (substring) in `s`** which contains **all the characters of `t` including their counts**.

If there is no such window, return an empty string `""`.

---

#### **Example 1:**

Input:

```csharp
string s = "ADOBECODEBANC";
string t = "ABC";
```

Output:

```
"BANC"
```

Explanation:

* `"BANC"` is the smallest substring of `s` containing all characters `'A'`, `'B'`, and `'C'`.

---

#### **Example 2:**

Input:

```csharp
string s = "a";
string t = "a";
```

Output:

```
"a"
```

---

#### **Example 3:**

Input:

```csharp
string s = "a";
string t = "aa";
```

Output:

```
""
```

Explanation: Not enough `'a'`s in `s`.

---

#### **Constraints:**

1. `1 <= s.Length, t.Length <= 10^5`
2. `s` and `t` consist of English letters.

---

#### **Hints / Approach:**

* Use a **sliding window + hashmap** approach:

  1. Maintain a **frequency map** for characters in `t`.
  2. Expand the window with the right pointer, update counts.
  3. When the window contains all characters of `t`, try shrinking it from the left to minimize length.
* Keep track of the **smallest valid window**.
* Time complexity: **O(n + m)** where `n = s.Length` and `m = t.Length`.
* Space complexity: **O(m)** for the hashmap.

---

If you want, I can also **draft a ready-to-use C# template/solution** for `MinimumWindowSubstring.cs` using **sliding window + hashmap**, ready for your repo.

Do you want me to do that?

*/
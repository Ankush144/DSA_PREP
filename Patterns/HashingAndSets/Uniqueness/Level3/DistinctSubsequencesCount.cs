using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Uniqueness.Level3
{
    public class DistinctSubsequencesCount
    {
    }
}

/*
    Here’s a complete **problem statement** for `DistinctSubsequencesCount.cs`:

---

### **Problem: Count Distinct Subsequences**

**Difficulty:** Hard
**Pattern:** Hashing / Dynamic Programming → Strings

---

#### **Problem Statement:**

Given a string `s`, count the number of **distinct non-empty subsequences** of `s`.

A **subsequence** of a string is a new string generated from the original string with **some characters (can be none) deleted** without changing the relative order of the remaining characters.

Return the answer **modulo 10^9 + 7** to avoid large numbers.

---

#### **Example 1:**

Input:

```csharp
string s = "abc";
```

Output:

```
7
```

Explanation: The distinct non-empty subsequences are:
`"a"`, `"b"`, `"c"`, `"ab"`, `"ac"`, `"bc"`, `"abc"`

---

#### **Example 2:**

Input:

```csharp
string s = "aba";
```

Output:

```
6
```

Explanation: The distinct non-empty subsequences are:
`"a"`, `"b"`, `"aa"`, `"ab"`, `"ba"`, `"aba"`

---

#### **Constraints:**

1. `1 <= s.Length <= 1000`
2. `s` consists of lowercase English letters.

---

#### **Hints / Approach:**

* Use **dynamic programming**:

  1. Let `dp[i]` represent the number of distinct subsequences for the first `i` characters.
  2. Use a **hashmap** to store the **last occurrence** of each character.
  3. When a character repeats, subtract the count of subsequences before its last occurrence to avoid duplicates.
* Time complexity: **O(n)**
* Space complexity: **O(n)**

---

If you want, I can also **draft a ready-to-use C# template/solution** for `DistinctSubsequencesCount.cs` using **DP + hashmap**, ready for your repo.

Do you want me to do that?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Uniqueness.Level1
{
    public class CheckUniqueCharactersInString
    {
    }
}

/*
    Here’s a complete **problem statement** for `CheckUniqueCharactersInString.cs`:

---

### **Problem: Check Unique Characters in a String**

**Difficulty:** Easy
**Pattern:** Hashing → Sets / Strings

---

#### **Problem Statement:**

Given a string `s`, determine if **all characters in the string are unique**.

Return `true` if every character appears **only once**, otherwise return `false`.

---

#### **Example 1:**

Input:

```csharp
string s = "leetcode";
```

Output:

```
false
```

Explanation: The character `'e'` appears more than once.

---

#### **Example 2:**

Input:

```csharp
string s = "abcde";
```

Output:

```
true
```

Explanation: All characters are unique.

---

#### **Constraints:**

1. `1 <= s.Length <= 10^5`
2. `s` consists of English letters, digits, and/or symbols.

---

#### **Hints / Approach:**

* Use a **HashSet** to track seen characters:

  1. Iterate through the string.
  2. If a character is already in the set, return `false`.
  3. Otherwise, add it to the set.
* Time complexity: **O(n)**
* Space complexity: **O(n)**
* **Follow-up:** Solve it using **constant space** if the string contains only lowercase letters (`a-z`) using a **bit vector**.

---

If you want, I can also **draft a ready-to-use C# template/solution** for `CheckUniqueCharactersInString.cs` using a **HashSet**, ready for your repo.

Do you want me to do that?
 
*/
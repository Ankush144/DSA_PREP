using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Uniqueness.Level1
{
    public class FirstNonRepeatingCharacter
    {
    }
}
/*
    Here’s a complete **problem statement** for `FirstNonRepeatingCharacter.cs`:

---

### **Problem: First Non-Repeating Character in a String**

**Difficulty:** Easy → Medium
**Pattern:** Hashing → Frequency Maps / Strings

---

#### **Problem Statement:**

Given a string `s`, find the **first character** that does **not repeat** anywhere in the string.

Return the character if it exists, otherwise return a special value (e.g., `'\0'` or `null`).

---

#### **Example 1:**

Input:

```csharp
string s = "leetcode";
```

Output:

```
'l'
```

Explanation: `'l'` is the first character that appears only once.

---

#### **Example 2:**

Input:

```csharp
string s = "aabbcc";
```

Output:

```
'\0'  // No non-repeating character
```

---

#### **Constraints:**

1. `1 <= s.Length <= 10^5`
2. `s` consists of English letters, digits, and/or symbols.

---

#### **Hints / Approach:**

* Use a **hashmap** to count the frequency of each character.
* Iterate through the string a second time and return the **first character with frequency = 1**.
* Time complexity: **O(n)**
* Space complexity: **O(n)**
* **Follow-up:** Can you solve it using **constant space** if only lowercase English letters are used?

---

If you want, I can also **draft a ready-to-use C# template/solution** for `FirstNonRepeatingCharacter.cs` using a **hashmap**, ready for your repo.

Do you want me to do that?
 
*/
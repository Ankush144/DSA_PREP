using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.FrequencyMaps.Level3
{
    public class AnagramGrouping
    {
    }
}

/*
    Here’s a clear **problem statement** for `AnagramGrouping.cs`:

---

### **Problem: Group Anagrams**

**Difficulty:** Medium → Hard
**Pattern:** Hashing → Frequency Maps / Strings

---

#### **Problem Statement:**

Given an array of strings `strs`, group the **anagrams** together.

An **anagram** is a word formed by rearranging the letters of another word, using all the original letters exactly once.

Return the result as a **list of lists of strings**, where each inner list contains words that are anagrams of each other. The order of the groups or the words inside the groups does not matter.

---

#### **Example 1:**

Input:

```csharp
string[] strs = {"eat", "tea", "tan", "ate", "nat", "bat"};
```

Output:

```
[
  ["eat","tea","ate"],
  ["tan","nat"],
  ["bat"]
]
```

Explanation:

* `"eat"`, `"tea"`, and `"ate"` are anagrams.
* `"tan"` and `"nat"` are anagrams.
* `"bat"` has no anagram in the array.

---

#### **Example 2:**

Input:

```csharp
string[] strs = {""};
```

Output:

```
[[""]]
```

---

#### **Constraints:**

1. `1 <= strs.Length <= 10^4`
2. `0 <= strs[i].Length <= 100`
3. `strs[i]` consists of lowercase English letters.

---

#### **Hints / Approach:**

* Use a **hashmap** where the key represents the character **signature** of the string:

  * Sort the string OR count the frequency of each character to create a unique key.
* Group all strings with the same key together.

---

If you want, I can also **draft a C# template/solution** for `AnagramGrouping.cs` that uses a hashmap to group anagrams, ready to paste into your repo.

Do you want me to do that?
 
*/
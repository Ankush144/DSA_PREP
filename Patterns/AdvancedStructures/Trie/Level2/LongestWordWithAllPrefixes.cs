using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Trie.Level2
{
    internal class LongestWordWithAllPrefixes
    {
    }
}
/*
    Here’s a clean **problem statement** for your `LongestWordWithAllPrefixes` class under
`Solve.Patterns.AdvancedStructures.Trie.Level2` 👇

---

## 🧩 **Problem Name:** Longest Word with All Prefixes

### **Problem Statement:**

Given a list of strings `words`, find the **longest word** such that **every prefix** of the word is also in the list.

If there are multiple answers, return the **lexicographically smallest** one.

---

### **Example 1:**

```text
Input: words = ["w","wo","wor","worl","world"]
Output: "world"
Explanation:  
- "world" has prefixes "w", "wo", "wor", "worl", all present in words.
```

### **Example 2:**

```text
Input: words = ["a", "banana", "app", "appl", "ap", "apply", "apple"]
Output: "apple"
Explanation: Both "apple" and "apply" satisfy the prefix condition, 
but "apple" is lexicographically smaller.
```

---

### **Constraints:**

* `1 <= words.length <= 10^5`
* `1 <= words[i].length <= 30`
* All strings contain lowercase letters `a-z`.

---

### **Hint / Approach:**

1. Insert all words into a **Trie**.
2. Mark nodes as **end-of-word**.
3. Perform **DFS** on the Trie:

   * Only continue down a path if the node is end-of-word.
   * Track the **longest word** and break ties lexicographically.
4. Return the longest word satisfying all prefix conditions.

**Time Complexity:** O(total characters in all words)
**Space Complexity:** O(total characters in all words)

---

### ✅ **Variants / Bonus:**

* Return **all words** satisfying the prefix condition.
* Find the **longest word with exactly k prefixes** present in the list.
* Solve using **sorting + set lookup** instead of Trie for simpler implementation.

---

I can also provide a **C# Trie-based skeleton** for this problem if you want.

Do you want me to do that next?
 
*/
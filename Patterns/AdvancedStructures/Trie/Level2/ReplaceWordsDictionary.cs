using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Trie.Level2
{
    internal class ReplaceWordsDictionary
    {
    }
}
/*
    Here’s a clean **problem statement** for your `ReplaceWordsDictionary` class under
`Solve.Patterns.AdvancedStructures.Trie.Level2` 👇

---

## 🧩 **Problem Name:** Replace Words Using Dictionary (Trie)

### **Problem Statement:**

Given a **dictionary** of words `dict` and a **sentence** consisting of space-separated words, replace **all words** in the sentence with the **shortest root word** from the dictionary that is a prefix of the word.

Return the **modified sentence**.

---

### **Example 1:**

```text
Input: dict = ["cat","bat","rat"], sentence = "the cattle was rattled by the battery"
Output: "the cat was rat by the bat"
Explanation:  
- "cattle" → "cat"  
- "rattled" → "rat"  
- "battery" → "bat"
```

### **Example 2:**

```text
Input: dict = ["a","b","c"], sentence = "aadsfasf absbs bbab cadsfafs"
Output: "a b b c"
```

---

### **Constraints:**

* `1 <= dict.length <= 10^5`
* `1 <= sentence.length <= 10^6`
* Words consist of lowercase letters `a-z`
* No duplicates in `dict`

---

### **Hint / Approach:**

1. Insert all dictionary words into a **Trie**.
2. For each word in the sentence:

   * Traverse the Trie to find the **shortest prefix** in the dictionary.
   * If found, replace the word; otherwise, keep it as is.
3. Construct and return the modified sentence.

**Time Complexity:** O(N × L) where N = number of words in the sentence, L = average length of words
**Space Complexity:** O(total characters in dict)

---

### ✅ **Variants / Bonus:**

* Return the **longest prefix** instead of the shortest.
* Support **wildcard characters** in dictionary roots.
* Solve using **sorting + set lookup** instead of Trie for smaller datasets.

---

I can also provide a **C# Trie-based skeleton** for this Replace Words problem if you want.

Do you want me to do that next?
 
*/
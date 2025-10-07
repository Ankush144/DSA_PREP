using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level3
{
    public class SubstringWithConcatenationOfAllWords
    {
    }
}
/*
    Here’s a clear **problem statement** for your `SubstringWithConcatenationOfAllWords` class in **Arrays & Strings → Sliding Window → Level 3**:

---

## **Problem Name:** Substring with Concatenation of All Words

### **Problem Statement:**

You are given a string `s` and an array of strings `words`, where all the strings in `words` are of the **same length**.

* Return all starting indices of substring(s) in `s` that is a **concatenation of each word in `words` exactly once**, without any intervening characters.
* The **order of concatenation does not matter**.

---

### **Example 1:**

```
Input: s = "barfoothefoobarman", words = ["foo","bar"]
Output: [0,9]
Explanation:
- Substrings starting at index 0: "barfoo"  
- Substrings starting at index 9: "foobar"
```

### **Example 2:**

```
Input: s = "wordgoodgoodgoodbestword", words = ["word","good","best","word"]
Output: []
```

---

### **Constraints:**

* `1 <= s.length <= 10^5`
* `1 <= words.length <= 5000`
* All `words[i].length` are the same
* `s` and `words[i]` consist of lowercase English letters

---

### **Hint / Approach:**

1. **Sliding window + hashmap approach:**

   * Length of window = `words.length * wordLength`
   * Use a frequency map for `words`
   * Slide over `s` in increments of 1 or `wordLength`, check if all words exist in the window exactly once

2. **Time Complexity:** O(n * wordLength)

3. **Space Complexity:** O(words.length * wordLength)

---

✅ **Tip for Interviews:**

* Classic **sliding window + hashmap problem**
* Variants include:

  * Find substring with concatenation of a **subset of words**
  * Sliding window substring problems
  * Substring with exactly K distinct characters

---

I can also **write a ready-to-use C# sliding window + hashmap skeleton** for `SubstringWithConcatenationOfAllWords` for direct practice.

Do you want me to do that?
 
*/
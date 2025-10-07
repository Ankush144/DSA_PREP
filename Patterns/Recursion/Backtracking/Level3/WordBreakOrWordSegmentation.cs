using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level3
{
    public class WordBreakOrWordSegmentation
    {
    }
}

/*
    Here’s a detailed **problem statement** for **Word Break / Word Segmentation** using **Backtracking / Recursion / DP**:

---

### **Problem: Word Break / Word Segmentation**

**Problem Statement:**
Given a string `s` and a dictionary of words `wordDict`, determine if `s` can be **segmented into a space-separated sequence of one or more dictionary words**.

* You may reuse the same word from the dictionary multiple times.
* Return `true` if at least one valid segmentation exists, otherwise `false`.

**Follow-up / Variation:**

* Return **all possible segmentations** of `s` into dictionary words.

---

### **Function Signature (C#):**

```csharp
bool WordBreak(string s, IList<string> wordDict);
List<string> WordBreakAll(string s, IList<string> wordDict);
```

---

### **Input:**

* `s` → string to segment
* `wordDict` → list of valid words (dictionary)

---

### **Output:**

* `WordBreak` → `true` if `s` can be segmented, `false` otherwise
* `WordBreakAll` → list of all possible segmentations as strings

---

### **Example 1 (Boolean Version):**

```
Input: s = "leetcode", wordDict = ["leet","code"]
Output: true
Explanation: "leetcode" can be segmented as "leet code"
```

### **Example 2 (All Segmentations Version):**

```
Input: s = "catsanddog", wordDict = ["cat","cats","and","sand","dog"]
Output: ["cats and dog","cat sand dog"]
```

---

### **Hints / Approach (Backtracking / DP):**

1. **Recursive Backtracking Template:**

   * Start from index 0.
   * Try every prefix `s[start:end]`.
   * If the prefix exists in the dictionary, recursively solve for the remaining string.
   * Backtrack to try other prefixes.

2. **Memoization / DP Optimization:**

   * Use a dictionary or array to **memoize results** for substring starting at index `i`.
   * Avoid recomputing results for the same starting index.

3. **Base Case:**

   * If `start` reaches the end of the string, return `true` (or add current segmentation to results).

4. **Time Complexity Consideration:**

   * Without memoization, worst case is exponential (`O(2^n)`).
   * With memoization, reduces to `O(n^2)` for Boolean check and reasonable performance for all segmentations.

---

### **Why this is great for Backtracking / DP:**

* Classic **string segmentation problem**.
* Teaches **recursive exploration with pruning and memoization**.
* Foundation for problems like **sentence generation, substring decomposition, and combinatorial string problems**.

---

If you want, I can **write the full C# backtracking + memoized implementation** for both **Word Break (Boolean)** and **Word Break All (All segmentations)**, ready to run.

Do you want me to do that?
 
*/
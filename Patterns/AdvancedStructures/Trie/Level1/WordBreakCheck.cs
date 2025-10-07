using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Trie.Level1
{
    internal class WordBreakCheck
    {
    }
}
/*
    Here’s a clean **problem statement** for your `WordBreakCheck` class under
`Solve.Patterns.AdvancedStructures.Trie.Level1` 👇

---

## 🧩 **Problem Name:** Word Break Check (Trie + DP)

### **Problem Statement:**

Given a string `s` and a dictionary of strings `wordDict`, determine if `s` can be segmented into a sequence of one or more dictionary words.

> You should implement a **Trie** to efficiently check dictionary words.

---

### **Example 1:**

```text
Input: s = "leetcode", wordDict = ["leet","code"]
Output: true
Explanation: s can be segmented as "leet code".
```

### **Example 2:**

```text
Input: s = "applepenapple", wordDict = ["apple","pen"]
Output: true
Explanation: s can be segmented as "apple pen apple".
```

### **Example 3:**

```text
Input: s = "catsandog", wordDict = ["cats","dog","sand","and","cat"]
Output: false
```

---

### **Constraints:**

* `1 <= s.length <= 300`
* `1 <= wordDict.length <= 1000`
* All strings consist of lowercase letters only.

---

### **Hint / Approach:**

1. Build a **Trie** from `wordDict`.
2. Use **DP** (`dp[i] = true` if `s[0..i-1]` can be segmented).
3. For each `i`, check if there is a `j < i` such that `dp[j]` is true and `s[j..i-1]` exists in the Trie.

**Time Complexity:** O(L × N) where L = length of s, N = average length of words in dictionary
**Space Complexity:** O(total characters in wordDict)

---

### ✅ **Variants / Bonus:**

* Return **all possible segmentations** of `s`
* Count the **number of valid segmentations**
* Solve using **BFS on Trie** instead of DP

---

I can also provide a **C# skeleton class** using Trie + DP for Word Break if you want.

Do you want me to do that next?
 
*/
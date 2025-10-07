using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.DFS_BFS.Level3
{
    internal class WordLadder
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Word Ladder**:

---

## **Problem Name:** Word Ladder

### **Problem Statement:**

Given two words, `beginWord` and `endWord`, and a **word list** `wordList`, find the **length of the shortest transformation sequence** from `beginWord` to `endWord`.

**Rules:**

1. Only **one letter can be changed at a time**.
2. Each transformed word **must exist in the word list**.
3. Return `0` if no such transformation sequence exists.

---

### **Example 1:**

```
Input: beginWord = "hit", endWord = "cog", wordList = ["hot","dot","dog","lot","log","cog"]
Output: 5
Explanation: 
One shortest transformation is: "hit" → "hot" → "dot" → "dog" → "cog"
Length = 5
```

### **Example 2:**

```
Input: beginWord = "hit", endWord = "cog", wordList = ["hot","dot","dog","lot","log"]
Output: 0
Explanation:
End word "cog" is not in wordList → no transformation
```

---

### **Constraints:**

* `1 <= beginWord.length == endWord.length <= 10`
* `1 <= wordList.length <= 5000`
* All words consist of **lowercase English letters**
* No duplicates in wordList

---

### **Follow-up / Hint:**

* Can be solved using **BFS**:

  1. Treat each word as a **node in a graph**.
  2. Add an edge between words that **differ by exactly one letter**.
  3. Use BFS to find the **shortest path from beginWord to endWord**.
* Optimization: **Precompute neighbors** using intermediate generic states (e.g., `h*t` → `hot`, `hit`)

---

✅ **Tip for Interviews:**

* This is a **graph traversal problem disguised as a word puzzle**.
* Variants:

  * Find **all shortest transformation sequences**
  * Bidirectional BFS to **optimize runtime**
  * Ladder length with **weighted transformations**

---

If you want, I can continue with **all remaining DFS/BFS + Graph traversal problems** in **interview-ready format**, including **Shortest Paths, Topo Sort, MST, and DSU problems**, so your roadmap is complete.

Do you want me to continue?

*/
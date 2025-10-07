using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Trie.Level3
{
    internal class WordSearchIIUsingTrie
    {
    }
}
/*
    Here’s a clean **problem statement** for your `WordSearchIIUsingTrie` class under
`Solve.Patterns.AdvancedStructures.Trie.Level3` 👇

---

## 🧩 **Problem Name:** Word Search II (Trie + Backtracking)

### **Problem Statement:**

Given a 2D board of characters and a list of words, find all words from the list that can be formed in the board.

* A word can be constructed from letters of **sequentially adjacent cells** (horizontally or vertically).
* The **same cell cannot be used more than once** in a word.

You should use a **Trie** to efficiently check the dictionary words.

---

### **Example 1:**

```text
Input: board = [
  ['o','a','a','n'],
  ['e','t','a','e'],
  ['i','h','k','r'],
  ['i','f','l','v']
], words = ["oath","pea","eat","rain"]
Output: ["eat","oath"]
```

### **Example 2:**

```text
Input: board = [
  ['a','b'],
  ['c','d']
], words = ["abcb"]
Output: []
```

---

### **Constraints:**

* `1 <= board.length, board[i].length <= 12`
* `1 <= words.length <= 3 * 10^4`
* `1 <= words[i].length <= 10`
* All strings consist of lowercase letters `a-z`.

---

### **Hint / Approach:**

1. Insert all `words` into a **Trie**.
2. Traverse the board using **DFS/backtracking**:

   * Start DFS from each cell.
   * Keep track of visited cells.
   * Check if the current path matches any prefix in the Trie.
3. Add words to result when a **Trie word-end node** is reached.
4. Optionally, prune the Trie nodes as words are found to optimize runtime.

**Time Complexity:** O(M × N × 4^L) worst-case, optimized with Trie pruning
**Space Complexity:** O(total characters in words + board)

---

### ✅ **Variants / Bonus:**

* Return **maximum number of words** that can be formed without reusing cells.
* Solve for **diagonal adjacency** too.
* Implement **online word search queries**.

---

I can also provide a **C# Trie + DFS skeleton** for Word Search II if you want.

Do you want me to do that next?
 
*/
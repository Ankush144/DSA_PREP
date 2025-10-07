using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Graphs.TopologicalSort.Level3
{
    internal class AlienDictionary
    {
    }
}
/*
Here’s a clear, interview-ready problem statement for **Alien Dictionary**:

---

## **Problem Name:** Alien Dictionary

### **Problem Statement:**

Given a list of words `words` from an alien language, where the words are **sorted lexicographically** according to the alien dictionary, derive the **order of characters** in the alien alphabet.

* Return a string representing the characters in **sorted order**.
* If there is **no valid order** (due to a cycle), return an empty string `""`.

---

### **Example 1:**

```
Input: words = ["wrt","wrf","er","ett","rftt"]
Output: "wertf"
Explanation:
- w → e → r → t → f
```

### **Example 2:**

```
Input: words = ["z","x","z"]
Output: ""
Explanation:
- Cycle exists: z → x → z → impossible
```

---

### **Constraints:**

* `1 <= words.length <= 1000`
* `1 <= words[i].length <= 100`
* Words consist of **lowercase English letters** only

---

### **Follow-up / Hint:**

* **Approach:** Use **topological sort on characters**:

  1. Build a **graph of characters**:

     * Compare each pair of consecutive words
     * For the first different character, add an edge `char1 → char2`
  2. Perform **topological sorting** using BFS (Kahn’s) or DFS.
  3. Detect **cycles**: if found → no valid order.

* Time complexity: **O(C + E)**,

  * C = total number of characters
  * E = number of edges between characters

* Space complexity: **O(C + E)**

---

✅ **Tip for Interviews:**

* Alien Dictionary combines **graph construction + topo sort + cycle detection**.
* Variants / Applications:

  * Inferring order from precedence constraints
  * Custom alphabet / language parsing
  * Task ordering with character dependencies

---

If you want, I can continue with **Minimum Height Trees, Critical Connections, and other advanced DFS/Topo Sort / Graph problems**, so your **Graph roadmap is fully level-wise for interviews**.

Do you want me to continue?
 
 
*/
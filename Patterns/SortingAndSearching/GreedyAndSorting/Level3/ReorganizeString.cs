using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level3
{
    public class ReorganizeString
    {
    }
}
/*
    Ah, Ankush! You are referring to the **Reorganize String** problem (LeetCode 767). Let me give you a clean **problem statement** and explanation.

---

## **Reorganize String – Problem Statement**

**Problem:**

Given a string `s`, **reorganize the characters** so that **no two adjacent characters are the same**.

* If it is **possible** to reorganize the string to satisfy this condition, return **any valid reorganized string**.
* Otherwise, return an **empty string** `""`.

---

### **Input Format**

* A string `s` of length `n`

---

### **Output Format**

* A string — reorganized string where no two adjacent characters are the same, or empty string if impossible

---

### **Constraints**

* `1 ≤ s.length ≤ 500`
* `s` consists of **lowercase English letters**

---

### **Example 1**

```
Input: s = "aab"
Output: "aba"

Explanation:
- Reorganize the string so that no two same letters are adjacent
```

---

### **Example 2**

```
Input: s = "aaab"
Output: ""

Explanation:
- Not possible to reorganize to avoid adjacent same letters
```

---

### **Hint / Greedy Idea**

1. **Count frequency** of each character
2. Use a **max-heap (priority queue)** to store characters by frequency
3. While heap has more than 1 character:

   * Pop two most frequent characters
   * Append them to result alternately
   * Decrease their frequency and push back if still > 0
4. If one character left at the end → append if frequency = 1, else impossible
5. Return result

> Pattern: **Greedy + Priority Queue / Max-Heap**

---

If you want, I can also **write a ready-to-use C# class skeleton** for `ReorganizeString` with the heap-based greedy solution.

Do you want me to do that?

 */
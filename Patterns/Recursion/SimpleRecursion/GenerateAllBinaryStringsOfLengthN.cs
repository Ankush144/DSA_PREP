using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class GenerateAllBinaryStringsOfLengthN
    {
    }
}
/*
    Sure, Ankush! Here’s the **Generate All Binary Strings of Length N** problem in a clean, interview-ready format.

---

## **Generate All Binary Strings of Length N – Problem Statement**

**Problem:**

Given an integer `n`, **generate all binary strings** of length `n` using recursion.

* Each string consists of only `0` and `1`.
* Return all strings in **any order**.

---

### **Input Format**

* An integer `n`

---

### **Output Format**

* List of strings → all binary strings of length `n`

---

### **Constraints**

* `1 ≤ n ≤ 20`

---

### **Example 1**

```
Input: n = 2
Output: ["00", "01", "10", "11"]

Explanation: All possible binary strings of length 2
```

---

### **Example 2**

```
Input: n = 3
Output: ["000","001","010","011","100","101","110","111"]
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If `n == 0` → return list with empty string `[""]`
2. Recursive case:

   * Generate all binary strings of length `n-1`
   * For each string, append `'0'` and `'1'` → form strings of length `n`
3. Return combined list

> Pattern: **Backtracking / Recursion with choices**

---

If you want, I can also **write a ready-to-use C# recursive function** for generating all binary strings of length `n`.

Do you want me to do that?

 */
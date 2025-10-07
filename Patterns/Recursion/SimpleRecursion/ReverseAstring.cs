using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class ReverseAstring
    {
    }
}
/*
    Sure, Ankush! Here’s the **Reverse a String** problem in a clean, interview-ready format.

---

## **Reverse a String – Problem Statement**

**Problem:**

Given a string `s`, **reverse it recursively**.

* Return the reversed string.

---

### **Input Format**

* A string `s`

---

### **Output Format**

* String → reversed string

---

### **Constraints**

* `1 ≤ length of s ≤ 10^5`

---

### **Example 1**

```
Input: s = "hello"
Output: "olleh"
```

---

### **Example 2**

```
Input: s = "racecar"
Output: "racecar"
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If the string is empty or has **1 character** → return the string itself
2. Recursive case:

   * Reverse the **substring excluding the first character**
   * Append the first character at the **end**

> Pattern: **Simple Recursion / String-based recursion**

---

If you want, I can also **write a ready-to-use C# recursive function** for reversing a string.

Do you want me to do that?

 */
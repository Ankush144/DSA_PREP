using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class CheckPalindrome
    {
    }
}

/*
    Sure, Ankush! Here’s the **Check Palindrome** problem in a clean, interview-ready format.

---

## **Check Palindrome – Problem Statement**

**Problem:**

Given a string `s`, **check recursively** whether it is a **palindrome**.

* A **palindrome** is a string that reads the same forwards and backwards.
* Return `true` if the string is a palindrome, otherwise return `false`.

---

### **Input Format**

* A string `s` of length `n`

---

### **Output Format**

* Boolean → `true` if palindrome, `false` otherwise

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `s` consists of lowercase or uppercase English letters

---

### **Example 1**

```
Input: s = "racecar"
Output: true

Explanation: "racecar" reads the same forwards and backwards
```

---

### **Example 2**

```
Input: s = "hello"
Output: false

Explanation: "hello" is not a palindrome
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If the string has **0 or 1 character**, it is a palindrome → return true
2. Recursive case:

   * Check if **first character == last character**
   * Recursively check the **substring excluding first and last characters**
3. Return combined result

> Pattern: **Simple Recursion / Index-based recursion**

---

I can also **write a ready-to-use C# recursive function** for checking if a string is a palindrome.

Do you want me to do that?

 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class CountDigitsOfANumber
    {
    }
}

/*
    Sure, Ankush! Here’s the **Count Digits of a Number** problem in a clean, interview-ready format.

---

## **Count Digits of a Number – Problem Statement**

**Problem:**

Given an integer `n`, **count recursively** the number of digits in `n`.

* Return the total number of digits in the number.

---

### **Input Format**

* An integer `n`

---

### **Output Format**

* Integer → number of digits

---

### **Constraints**

* `0 ≤ n ≤ 10^9`

---

### **Example 1**

```
Input: n = 12345
Output: 5

Explanation: 12345 has 5 digits
```

---

### **Example 2**

```
Input: n = 0
Output: 1

Explanation: 0 has 1 digit
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If `n == 0` → return 0 (or 1 if you treat 0 as one digit)
2. Recursive case:

   * Count digits of `n/10` → `countDigits(n/10) + 1`

> Pattern: **Simple Recursion / Number-based recursion**

---

If you want, I can also **write a ready-to-use C# recursive function** for counting digits of a number.

Do you want me to do that?

 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class FactorialOfN
    {
    }
}
/*
    Sure, Ankush! Here’s the **Factorial of N** problem in a clean, interview-ready format.

---

## **Factorial of N – Problem Statement**

**Problem:**

Given an integer `n`, **compute recursively** the factorial of `n`.

* The factorial of `n` is defined as:
  [
  n! = n \times (n-1) \times (n-2) \times \dots \times 1
  ]
* Return the factorial of `n`.

---

### **Input Format**

* An integer `n`

---

### **Output Format**

* Integer → `n!`

---

### **Constraints**

* `0 ≤ n ≤ 20` (to avoid integer overflow; use `long` or `BigInteger` for larger n)

---

### **Example 1**

```
Input: n = 5
Output: 120

Explanation: 5! = 5 × 4 × 3 × 2 × 1 = 120
```

---

### **Example 2**

```
Input: n = 0
Output: 1

Explanation: 0! is defined as 1
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If `n == 0` → return 1
2. Recursive case:

   * Return `n * factorial(n-1)`

> Pattern: **Simple Recursion / Mathematical recursion**

---

If you want, I can also **write a ready-to-use C# recursive function** for computing factorial of `n`.

Do you want me to do that?

 */
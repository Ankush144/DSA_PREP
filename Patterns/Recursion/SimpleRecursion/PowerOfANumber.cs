using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    public class PowerOfANumber
    {
    }
}
/*
    Ah, Ankush! **Power of a Number** is essentially the same as the **Power Function** we just discussed. Let me summarize it in a concise, interview-ready format.

---

## **Power of a Number – Problem Statement**

**Problem:**

Given two integers `x` and `n`, **compute recursively** (x^n) (x raised to the power n).

* Return (x^n).

---

### **Input Format**

* Integer `x` → base
* Integer `n` → exponent (non-negative)

---

### **Output Format**

* Integer → (x^n)

---

### **Constraints**

* `0 ≤ x ≤ 10^9`
* `0 ≤ n ≤ 10^5`

---

### **Example 1**

```
Input: x = 2, n = 3
Output: 8

Explanation: 2^3 = 2 × 2 × 2 = 8
```

---

### **Example 2**

```
Input: x = 5, n = 0
Output: 1
```

---

### **Hint / Recursive Idea**

1. **Base case:**

   * If `n == 0` → return 1
2. **Recursive case:**

   * Return `x * power(x, n-1)`

**Optimized version (Divide & Conquer / Exponentiation by Squaring):**

* If `n` is even → `power(x, n/2) * power(x, n/2)`
* If `n` is odd → `x * power(x, n-1)`

> Pattern: **Simple Recursion / Divide & Conquer**

---

If you want, I can also **write a ready-to-use C# recursive function** for `PowerOfANumber`, including **optimized exponentiation**.

Do you want me to do that?

 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class PowerFunction
    {
    }
}

/*
    Sure, Ankush! Here’s the **Power Function** problem in a clean, interview-ready format.

---

## **Power Function – Problem Statement**

**Problem:**

Given two integers `x` and `n`, **compute recursively** (x^n) (x raised to the power n).

* Return the result of (x^n).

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
Input: x = 2, n = 5
Output: 32

Explanation: 2^5 = 2 × 2 × 2 × 2 × 2 = 32
```

---

### **Example 2**

```
Input: x = 3, n = 0
Output: 1

Explanation: Any number to the power 0 is 1
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If `n == 0` → return 1
   * If `n == 1` → return x
2. Recursive case:

   * Return `x * power(x, n-1)`

**Optimized version (Divide & Conquer / Exponentiation by Squaring):**

* If `n` is even → `power(x, n/2) * power(x, n/2)`
* If `n` is odd → `x * power(x, n-1)`

> Pattern: **Simple Recursion / Divide & Conquer**

---

If you want, I can also **write a ready-to-use C# recursive function** for both **simple recursion** and **optimized exponentiation**.

Do you want me to do that?

 */
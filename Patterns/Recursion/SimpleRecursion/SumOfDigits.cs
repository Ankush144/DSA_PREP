using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class SumOfDigits
    {
    }
}
/*
    Sure, Ankush! Here’s the **Sum of Digits** problem in a clean, interview-ready format.

---

## **Sum of Digits – Problem Statement**

**Problem:**

Given a non-negative integer `n`, **compute recursively** the sum of its digits.

* Return the sum as an integer.

---

### **Input Format**

* An integer `n`

---

### **Output Format**

* Integer → sum of all digits in `n`

---

### **Constraints**

* `0 ≤ n ≤ 10^9`

---

### **Example 1**

```
Input: n = 12345
Output: 15

Explanation: 1 + 2 + 3 + 4 + 5 = 15
```

---

### **Example 2**

```
Input: n = 0
Output: 0
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If `n == 0` → return 0
2. Recursive case:

   * Sum of digits = `(n % 10) + sum of digits of n/10`

> Pattern: **Simple Recursion / Number-based recursion**

---

If you want, I can also **write a ready-to-use C# recursive function** for computing the sum of digits.

Do you want me to do that?

 */
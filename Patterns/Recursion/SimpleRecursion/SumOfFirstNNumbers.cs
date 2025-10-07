using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class SumOfFirstNNumbers
    {
    }
}
/*
    Sure, Ankush! Here’s the **Sum of First N Numbers** problem in a clean, interview-ready format.

---

## **Sum of First N Numbers – Problem Statement**

**Problem:**

Given a positive integer `n`, **compute recursively** the sum of the first `n` natural numbers.

* Return the sum as an integer.

---

### **Input Format**

* An integer `n`

---

### **Output Format**

* Integer → sum of first `n` natural numbers

---

### **Constraints**

* `1 ≤ n ≤ 10^5`

---

### **Example 1**

```
Input: n = 5
Output: 15

Explanation: 1 + 2 + 3 + 4 + 5 = 15
```

---

### **Example 2**

```
Input: n = 10
Output: 55
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If `n == 0` → return 0
2. Recursive case:

   * Sum of first `n` numbers = `n + sum of first n-1 numbers`
   * Call recursively with `n-1`

> Pattern: **Simple Recursion / Number-based recursion**

---

If you want, I can also **write a ready-to-use C# recursive function** for computing the sum of first `n` numbers.

Do you want me to do that?

 */
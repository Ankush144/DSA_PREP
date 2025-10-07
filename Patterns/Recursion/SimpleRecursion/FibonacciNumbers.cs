using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class FibonacciNumbers
    {
    }
}

/*
    Sure, Ankush! Here’s the **Fibonacci Numbers** problem in a clean, interview-ready format.

---

## **Fibonacci Numbers – Problem Statement**

**Problem:**

Given an integer `n`, **compute recursively** the `n`-th Fibonacci number.

* The Fibonacci sequence is defined as:
  [
  F(0) = 0, \quad F(1) = 1, \quad F(n) = F(n-1) + F(n-2) \text{ for } n \ge 2
  ]
* Return the `n`-th Fibonacci number.

---

### **Input Format**

* An integer `n`

---

### **Output Format**

* Integer → the `n`-th Fibonacci number

---

### **Constraints**

* `0 ≤ n ≤ 30` (for simple recursion; larger `n` → use memoization / DP)

---

### **Example 1**

```
Input: n = 5
Output: 5

Explanation: Fibonacci sequence: 0, 1, 1, 2, 3, 5 → 5th Fibonacci number is 5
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
   * If `n == 1` → return 1
2. Recursive case:

   * Return `fib(n-1) + fib(n-2)`

> Pattern: **Simple Recursion / Mathematical recursion**

---

If you want, I can also **write a ready-to-use C# recursive function** for computing Fibonacci numbers (both simple recursion and optimized with memoization).

Do you want me to do that?

 */
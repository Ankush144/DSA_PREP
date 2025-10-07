using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Fibonacci.Level1
{
    internal class FibonacciNumber
    {
    }
}
/*
  Here’s a **clear problem statement** for your `FibonacciNumber` class in **Fibonacci / Level 1 DP**:

---

## **Problem Name:** Fibonacci Number

### **Problem Statement:**

Given an integer `n`, calculate the **nth Fibonacci number**.

* The Fibonacci sequence is defined as:

  ```
  F(0) = 0
  F(1) = 1
  F(n) = F(n-1) + F(n-2)  for n >= 2
  ```

* Return the value of `F(n)`.

---

### **Example 1:**

```
Input: n = 5
Output: 5
Explanation: Fibonacci sequence: 0, 1, 1, 2, 3, 5
```

### **Example 2:**

```
Input: n = 10
Output: 55
```

---

### **Constraints:**

* `0 <= n <= 45`

---

### **Hint / Approach:**

* **Recursion + Memoization** (Top-down DP)
* **Iterative DP (Bottom-up)**
* **Space optimization:** Only store the last two Fibonacci numbers instead of the full DP array

---

✅ **Tip for Interviews:**

* This is the **foundation of many DP problems**, including:

  * Climbing Stairs
  * K-step Fibonacci
  * Counting sequences

---

If you want, I can **also write a ready-to-use C# DP solution skeleton** for `FibonacciNumber`, optimized with **O(1) space**, so you can practice immediately.

Do you want me to do that?
   
     
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level1
{
    internal class PrintNumbersFrom1toN
    {
    }
}

/*
 Here’s a detailed **problem statement** for **Print Numbers from 1 to N** using **Recursion / Backtracking**:

---

### **Problem: Print Numbers from 1 to N**

**Problem Statement:**
Given a positive integer `n`, print all numbers from `1` to `n` in **increasing order** using **recursion**.

You **cannot** use loops; you must solve it **recursively**.

---

### **Function Signature (C#):**

```csharp
void PrintNumbers(int n);
```

---

### **Input:**

* `n` → a positive integer (1 ≤ n ≤ 10^5)

---

### **Output:**

* Print or return numbers from `1` to `n` in increasing order.

---

### **Example 1:**

```
Input: n = 5
Output: 1 2 3 4 5
```

### **Example 2:**

```
Input: n = 1
Output: 1
```

---

### **Hints / Approach (Recursion):**

1. **Base Case:**

   * If `n == 0`, return (stop recursion).

2. **Recursive Case:**

   * First, recursively print numbers from `1` to `n-1`.
   * Then print `n`.

```text
PrintNumbers(n):
    if n == 0: return
    PrintNumbers(n-1)
    print n
```

3. **Alternative (Backtracking style):**

   * You can also build a list while recursing and **backtrack** to fill it in order.

---

### **Why this is good for recursion practice:**

* Simple, **easy-to-visualize recursion**.
* Teaches **how recursion builds a call stack** and executes in reverse order.
* Foundation for more complex **recursive sequences or patterns**.

---

If you want, I can **write the full C# implementation** for printing numbers from 1 to N recursively, including a version that **returns a list instead of printing** for better testing.

Do you want me to do that?

 */
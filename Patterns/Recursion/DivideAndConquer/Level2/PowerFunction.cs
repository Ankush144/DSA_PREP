using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.DivideAndConquer.Level2
{
    internal class PowerFunction
    {
    }
}

/*
    Here’s a detailed **problem statement** for **Power Function** using **Divide and Conquer**:

---

### **Problem: Power Function (x^n)**

**Problem Statement:**
Given two integers `x` and `n`, compute (x^n) (x raised to the power n) using **divide and conquer**, i.e., recursively and efficiently.

You must aim for **O(log n)** time complexity.

---

### **Function Signature (C#):**

```csharp
double Power(double x, int n)
```

---

### **Input:**

* `x` → base (can be positive, negative, or zero)
* `n` → exponent (can be positive, negative, or zero)

---

### **Output:**

* Returns the value of (x^n).

---

### **Example 1:**

```
Input: x = 2, n = 10  
Output: 1024
```

### **Example 2:**

```
Input: x = 3, n = 5  
Output: 243
```

### **Example 3 (Negative Exponent):**

```
Input: x = 2, n = -3  
Output: 0.125
Explanation: 2^-3 = 1/(2^3) = 1/8 = 0.125
```

---

### **Constraints:**

* -10^9 ≤ x ≤ 10^9
* -10^9 ≤ n ≤ 10^9

---

### **Hints / Approach:**

1. **Base Case:**

   * If n == 0, return 1.
   * If n == 1, return x.
2. **Divide:**

   * Compute half power: `half = Power(x, n/2)`.
3. **Conquer / Combine:**

   * If n is even: `result = half * half`
   * If n is odd: `result = half * half * x`
4. **Handle Negative n:**

   * If n < 0, compute `1 / Power(x, -n)`

---

✅ **Why this is great for D&C:**

* Teaches **recursive splitting of problem size by half**, which is a key divide and conquer technique.
* Helps understand **optimization from O(n) → O(log n)**.

---

If you want, I can also **write the full C# divide and conquer implementation for PowerFunction** so you can test it.

Do you want me to do that?
 
*/
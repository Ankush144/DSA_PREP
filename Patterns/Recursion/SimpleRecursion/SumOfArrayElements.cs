using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class SumOfArrayElements
    {
    }
}
/*  
Sure, Ankush! Here’s the **Sum of Array Elements** problem in a clean, interview-ready format.

---

## **Sum of Array Elements – Problem Statement**

**Problem:**

Given an array of integers `arr[]` of size `n`, **compute recursively** the sum of all elements in the array.

* Return the sum as an integer.

---

### **Input Format**

* Integer array `arr[]` of size `n`

---

### **Output Format**

* Integer → sum of all elements

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `-10^9 ≤ arr[i] ≤ 10^9`

---

### **Example 1**

```
Input: arr = [1, 2, 3, 4, 5]
Output: 15

Explanation: 1 + 2 + 3 + 4 + 5 = 15
```

---

### **Example 2**

```
Input: arr = [10, -2, 7]
Output: 15

Explanation: 10 + (-2) + 7 = 15
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If array has **1 element** → return that element
   * If array is empty → return 0
2. Recursive case:

   * Sum of array = `arr[0] + sum of rest of the array`
   * Call recursively for the **rest of the array**

> Pattern: **Simple Recursion / Array-based recursion**

---

If you want, I can also **write a ready-to-use C# recursive function** for summing array elements.

Do you want me to do that?
    
 */
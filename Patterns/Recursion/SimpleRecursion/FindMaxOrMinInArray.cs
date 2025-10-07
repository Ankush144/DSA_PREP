using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    public class FindMaxOrMinInArray
    {
    }
}
/*
    Sure, Ankush! Here’s the **Find Maximum or Minimum in an Array** problem in a clean, interview-ready format.

---

## **Find Maximum / Minimum in Array – Problem Statement**

**Problem:**

Given an array of integers `arr[]` of size `n`, **find recursively** the **maximum** or **minimum** element in the array.

* Return the maximum (or minimum) value.

---

### **Input Format**

* Integer array `arr[]` of size `n`

---

### **Output Format**

* Integer → maximum or minimum value in the array

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `-10^9 ≤ arr[i] ≤ 10^9`

---

### **Example 1 (Maximum)**

```
Input: arr = [3, 1, 7, 0, 4]
Output: 7

Explanation: Maximum element in the array is 7
```

---

### **Example 2 (Minimum)**

```
Input: arr = [3, 1, 7, 0, 4]
Output: 0

Explanation: Minimum element in the array is 0
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If array has **1 element** → return that element
2. Recursive case:

   * Find maximum (or minimum) in **rest of the array**
   * Compare with first element → return the larger (or smaller) one

> Pattern: **Simple Recursion / Divide & Conquer**

---

If you want, I can also **write a ready-to-use C# recursive function** for finding the maximum or minimum in an array.

Do you want me to do that?

 */
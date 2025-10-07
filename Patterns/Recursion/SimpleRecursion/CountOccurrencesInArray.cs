using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class CountOccurrencesInArray
    {
    }
}

/*
    Sure, Ankush! Here’s the **Count Occurrences in Array** problem in a clean, interview-style format.

---

## **Count Occurrences in Array – Problem Statement**

**Problem:**

Given an array of integers `arr[]` of size `n` and an integer `x`, **count recursively** how many times `x` occurs in the array.

* Return the total number of occurrences of `x` in `arr[]`.

---

### **Input Format**

* Integer array `arr[]` of size `n`
* Integer `x`

---

### **Output Format**

* Integer → number of occurrences of `x`

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `-10^9 ≤ arr[i], x ≤ 10^9`

---

### **Example 1**

```
Input: arr = [1, 2, 3, 2, 4, 2], x = 2
Output: 3

Explanation: 2 occurs 3 times in the array
```

---

### **Example 2**

```
Input: arr = [5, 5, 5, 5], x = 5
Output: 4
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If array is empty (or index < 0) → return 0
2. Recursive case:

   * Count occurrences in the **rest of the array**
   * If current element `arr[i] == x` → `1 + countRest`
   * Else → `countRest`

> Pattern: **Simple Recursion / Array-based recursion**

---

If you want, I can also **write a ready-to-use C# recursive function** for counting occurrences in an array.

Do you want me to do that?

 */
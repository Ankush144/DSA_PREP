using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class CheckifArrayIsSorted
    {
    }
}

/*
    Sure, Ankush! Here’s the **Check if Array is Sorted** problem in a clean, interview-style format.

---

## **Check if Array is Sorted – Problem Statement**

**Problem:**

Given an array of integers `arr[]` of size `n`, **check recursively** whether the array is **sorted in strictly increasing order**.

* Return `true` if the array is sorted.
* Otherwise, return `false`.

---

### **Input Format**

* An integer array `arr[]` of size `n`

---

### **Output Format**

* Boolean → `true` if sorted, `false` otherwise

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `-10^9 ≤ arr[i] ≤ 10^9`

---

### **Example 1**

```
Input: arr = [1, 2, 3, 4, 5]
Output: true

Explanation: Each element is less than the next element
```

---

### **Example 2**

```
Input: arr = [1, 3, 2, 4, 5]
Output: false

Explanation: arr[1] = 3 > arr[2] = 2 → not sorted
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If array has **0 or 1 element**, it is sorted → return true
2. Recursive case:

   * Check if **first element ≤ second element** AND **rest of the array is sorted** recursively
3. Return combined result

> Pattern: **Simple Recursion / Index-based recursion**

---

If you want, I can also **write a ready-to-use C# recursive function** for checking if an array is sorted.

Do you want me to do that?

 */
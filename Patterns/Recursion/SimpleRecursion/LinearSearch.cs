using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class LinearSearch
    {
    }
}
/*
    Sure, Ankush! Here’s the **Linear Search** problem in a clean, interview-ready format.

---

## **Linear Search – Problem Statement**

**Problem:**

Given an array of integers `arr[]` of size `n` and an integer `target`, **find recursively** whether `target` exists in the array.

* Return the **index** of `target` if found, otherwise return `-1`.

---

### **Input Format**

* Integer array `arr[]` of size `n`
* Integer `target`

---

### **Output Format**

* Integer → index of `target` in the array (first occurrence) or `-1` if not found

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `-10^9 ≤ arr[i], target ≤ 10^9`

---

### **Example 1**

```
Input: arr = [1, 3, 5, 7, 9], target = 5
Output: 2

Explanation: 5 is at index 2
```

---

### **Example 2**

```
Input: arr = [1, 3, 5, 7, 9], target = 6
Output: -1

Explanation: 6 is not in the array
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If index >= array length → return -1 (not found)
2. Recursive case:

   * If `arr[index] == target` → return index
   * Else → search in rest of array (`index + 1`)

> Pattern: **Simple Recursion / Array-based recursion**

---

If you want, I can also **write a ready-to-use C# recursive function** for linear search.

Do you want me to do that?

 */
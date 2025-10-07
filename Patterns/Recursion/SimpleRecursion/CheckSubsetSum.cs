using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.SimpleRecursion
{
    internal class CheckSubsetSum
    {
    }
}
/*
    Sure, Ankush! Here’s the **Subset Sum** problem in a clean, interview-ready format.

---

## **Check Subset Sum – Problem Statement**

**Problem:**

Given an array of integers `arr[]` of size `n` and an integer `sum`, determine **recursively** whether there exists a **subset of the array** whose elements sum up exactly to `sum`.

* Return `true` if such a subset exists, otherwise return `false`.

---

### **Input Format**

* Integer array `arr[]` of size `n`
* Integer `sum`

---

### **Output Format**

* Boolean → `true` if subset exists, `false` otherwise

---

### **Constraints**

* `1 ≤ n ≤ 20` (for simple recursion; larger n → use DP)
* `-10^9 ≤ arr[i] ≤ 10^9`
* `0 ≤ sum ≤ 10^9`

---

### **Example 1**

```
Input: arr = [3, 34, 4, 12, 5, 2], sum = 9
Output: true

Explanation: Subset [4,5] sums to 9
```

---

### **Example 2**

```
Input: arr = [1,2,3,7], sum = 6
Output: true

Explanation: Subset [1,2,3] sums to 6
```

---

### **Example 3**

```
Input: arr = [1,2,5], sum = 4
Output: false

Explanation: No subset sums to 4
```

---

### **Hint / Recursive Idea**

1. Base case:

   * If `sum == 0` → return true (empty subset)
   * If `n == 0` and `sum != 0` → return false
2. Recursive case:

   * **Include last element** → check if `subsetSum(arr, n-1, sum - arr[n-1])`
   * **Exclude last element** → check if `subsetSum(arr, n-1, sum)`
3. Return `include || exclude`

> Pattern: **Simple Recursion / Divide & Conquer**

---

If you want, I can also **write a ready-to-use C# recursive function** for Subset Sum.

Do you want me to do that?

 */
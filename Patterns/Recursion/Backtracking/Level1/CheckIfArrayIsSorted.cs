using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level1
{
    internal class CheckIfArrayIsSorted
    {
    }
}
/*
    Here’s a clear **problem statement** for **Check if Array is Sorted**:

---

### **Problem: Check If Array Is Sorted**

**Problem Statement:**
Given an array of integers, determine if the array is **sorted in non-decreasing order**.

You must solve this **recursively**, without using loops.

---

### **Function Signature (C#):**

```csharp
bool IsArraySorted(int[] arr, int index)
```

---

### **Input:**

* `arr` → an array of integers of size `n`
* `index` → the current index to check (usually start with 0)

---

### **Output:**

* Returns `true` if the array is sorted in non-decreasing order.
* Returns `false` otherwise.

---

### **Example 1:**

```
Input: arr = [1, 2, 3, 4, 5], index = 0  
Output: true
```

### **Example 2:**

```
Input: arr = [1, 3, 2, 4, 5], index = 0  
Output: false
```

---

### **Constraints:**

* 1 ≤ n ≤ 10^5
* -10^9 ≤ arr[i] ≤ 10^9

---

### **Hints / Approach (Recursion):**

1. **Base Case:**

   * If `index` reaches `arr.Length - 1`, return `true`.
2. **Recursive Case:**

   * If `arr[index] > arr[index + 1]`, return `false`.
   * Otherwise, recursively check the rest of the array:

     ```csharp
     return IsArraySorted(arr, index + 1);
     ```

---

✅ **Why this is good for recursion practice:**

* Simple, easy-to-visualize recursion.
* Teaches **breaking a problem into smaller subproblems**.
* Foundation for more complex recursive array problems like **maximum element, sum, or binary search**.

---

If you want, I can also **write the full recursive C# implementation** for this problem that you can test directly.

Do you want me to do that?

 */
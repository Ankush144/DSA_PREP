using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.DivideAndConquer.Level1
{
    public class CheckIfArrayIsSorted
    {
    }
}
/*

Here’s a clear **problem statement** for **CheckIfArrayIsSorted** using divide and conquer:

---

### **Problem: Check if Array is Sorted**

**Problem Statement:**
Given an array of `n` integers, write a function to determine whether the array is sorted in **ascending order** using a **divide and conquer** approach.

**Function Signature:**

```csharp
bool IsSorted(int[] arr, int start, int end)
```

**Input:**

* `arr` → an array of integers of size `n`
* `start` → starting index of the current subarray
* `end` → ending index of the current subarray

**Output:**

* `true` if the array is sorted in ascending order
* `false` otherwise

---

### **Example 1:**

```
Input: arr = [1, 2, 3, 4, 5], start = 0, end = 4  
Output: true
```

### **Example 2:**

```
Input: arr = [1, 3, 2, 4, 5], start = 0, end = 4  
Output: false
```

---

### **Constraints:**

* 1 ≤ n ≤ 10^5
* -10^9 ≤ arr[i] ≤ 10^9

---

### **Hints / Approach:**

1. Base Case: If the subarray has 1 or 0 elements → return `true`.
2. Divide the array into two halves.
3. Recursively check if **left half** and **right half** are sorted.
4. Also, check if the **last element of left half ≤ first element of right half**.
5. Return `true` only if all checks pass.

---

If you want, I can also **write the C# divide and conquer code for this problem** so you can compare your solution.

Do you want me to do that?
    

 */
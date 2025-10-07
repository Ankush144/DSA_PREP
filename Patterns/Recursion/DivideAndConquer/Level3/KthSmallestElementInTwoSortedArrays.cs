using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.DivideAndConquer.Level3
{
    internal class KthSmallestElementInTwoSortedArrays
    {
    }
}
/*
    Here’s a detailed **problem statement** for **Kth Smallest Element in Two Sorted Arrays** using **Divide and Conquer**:

---

### **Problem: Kth Smallest Element in Two Sorted Arrays**

**Problem Statement:**
Given two sorted arrays `arr1` and `arr2` of sizes `m` and `n` respectively, find the **k-th smallest element** in the combined sorted array **without merging them**.

You must solve this using a **divide and conquer approach** in **O(log(min(m, n)))** time.

---

### **Function Signature (C#):**

```csharp
int KthSmallest(int[] arr1, int[] arr2, int k)
```

---

### **Input:**

* `arr1` → first sorted array of size `m`
* `arr2` → second sorted array of size `n`
* `k` → the position (1-based) of the element to find in the merged sorted array

---

### **Output:**

* Returns the **k-th smallest element** in the combined array.

---

### **Example 1:**

```
Input: arr1 = [1, 3, 5], arr2 = [2, 4, 6], k = 4  
Output: 4  
Explanation: Combined sorted array = [1,2,3,4,5,6], 4th smallest = 4
```

### **Example 2:**

```
Input: arr1 = [1, 2], arr2 = [3, 4, 5, 6], k = 5  
Output: 5  
Explanation: Combined sorted array = [1,2,3,4,5,6], 5th smallest = 5
```

---

### **Constraints:**

* 1 ≤ m, n ≤ 10^5
* 1 ≤ k ≤ m + n
* Elements of both arrays are sorted in ascending order.

---

### **Hints / Approach:**

1. Compare elements at `i = min(m, k/2)` in `arr1` and `j = k - i` in `arr2`.
2. Recursively **discard the smaller half** of one array.
3. Adjust `k` accordingly and repeat until `k == 1`.
4. Base Cases:

   * If one array is empty, return the k-th element from the other.
   * If k == 1, return the smaller of the first elements of both arrays.

---

✅ **Why this is great for D&C:**

* Classic example of **divide and conquer in logarithmic time**.
* Teaches **splitting problem size efficiently** without merging arrays.

---

If you want, I can also **write the full C# divide and conquer implementation for finding Kth smallest element** so you can run and test it.

Do you want me to do that?

 */
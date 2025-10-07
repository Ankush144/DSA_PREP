using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.DivideAndConquer.Level3
{
    internal class MedianOfTwoSortedArrays
    {
    }
}

/*
    Here’s a detailed **problem statement** for **Median of Two Sorted Arrays** using **Divide and Conquer**:

---

### **Problem: Median of Two Sorted Arrays**

**Problem Statement:**
Given two sorted arrays `arr1` and `arr2` of sizes `m` and `n` respectively, find the **median** of the combined sorted array **without merging the arrays**.

You must solve this using a **divide and conquer approach** in **O(log(min(m, n)))** time.

---

### **Function Signature (C#):**

```csharp
double FindMedianSortedArrays(int[] arr1, int[] arr2)
```

---

### **Input:**

* `arr1` → first sorted array of size `m`
* `arr2` → second sorted array of size `n`

---

### **Output:**

* Returns the **median value** (double) of the combined array.

---

### **Example 1:**

```
Input: arr1 = [1, 3], arr2 = [2]  
Output: 2.0  
Explanation: Combined array = [1, 2, 3], median = 2
```

### **Example 2:**

```
Input: arr1 = [1, 2], arr2 = [3, 4]  
Output: 2.5  
Explanation: Combined array = [1, 2, 3, 4], median = (2 + 3)/2 = 2.5
```

---

### **Constraints:**

* 0 ≤ m, n ≤ 10^5
* Elements of both arrays are sorted in ascending order.
* Combined array may have even or odd length.

---

### **Hints / Approach:**

1. Let `m = arr1.Length`, `n = arr2.Length`. Always binary search the **smaller array**.
2. Find a partition `i` in `arr1` and `j = (m+n+1)/2 - i` in `arr2` such that:

   * `arr1[i-1] ≤ arr2[j]` and `arr2[j-1] ≤ arr1[i]`
3. Then:

   * If total length is even, median = `(max(arr1[i-1], arr2[j-1]) + min(arr1[i], arr2[j])) / 2`
   * If total length is odd, median = `max(arr1[i-1], arr2[j-1])`
4. Use **binary search** on the smaller array to find correct `i`.

---

✅ **Why this is great for D&C:**

* Classic **divide and conquer + binary search** problem.
* Teaches **splitting search space logarithmically** rather than merging arrays.
* Highly optimized compared to naive O(m+n) merge approach.

---

If you want, I can also **write the full C# divide and conquer implementation for Median of Two Sorted Arrays** so you can run it directly.

Do you want me to do that?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.DivideAndConquer.Level2
{
    internal class MaximumSubarraySum
    {
    }
}

/*
     Here’s a detailed **problem statement** for **Maximum Subarray Sum** using **Divide and Conquer**:

---

### **Problem: Maximum Subarray Sum (Divide & Conquer)**

**Problem Statement:**
Given an array of `n` integers (can be positive, negative, or zero), find the **sum of the contiguous subarray** with the **maximum sum**.

You must solve this using a **divide and conquer approach**, not Kadane’s algorithm.

---

### **Function Signature (C#):**

```csharp
int MaxSubarraySum(int[] arr, int start, int end)
```

---

### **Input:**

* `arr` → an array of integers of size `n`
* `start` → starting index of the current subarray
* `end` → ending index of the current subarray

---

### **Output:**

* Returns the **maximum sum** of any contiguous subarray within `arr[start..end]`.

---

### **Example 1:**

```
Input: arr = [-2,1,-3,4,-1,2,1,-5,4], start = 0, end = 8  
Output: 6  
Explanation: The subarray [4,-1,2,1] has the maximum sum = 6
```

### **Example 2:**

```
Input: arr = [1,2,3,4,5], start = 0, end = 4  
Output: 15  
Explanation: The whole array is the maximum subarray
```

---

### **Constraints:**

* 1 ≤ n ≤ 10^5
* -10^9 ≤ arr[i] ≤ 10^9

---

### **Hints / Approach:**

1. **Base Case:** If the subarray has one element, return that element.
2. **Divide:** Split the array into two halves.
3. **Conquer:** Recursively find the **maximum subarray sum** in the left and right halves.
4. **Combine (Cross Sum):**

   * Compute the maximum subarray sum that **crosses the middle**.
   * This includes the **maximum suffix of the left half** + **maximum prefix of the right half**.
5. Return the **maximum of left, right, and crossing sums**.

---

✅ **Why this is great for D&C:**

* Classic divide and conquer problem that teaches **splitting, conquering, and merging results**.
* Good for understanding **subarray problems recursively**.

---

If you want, I can also **write the full C# divide and conquer implementation for MaximumSubarraySum** so you can test it.

Do you want me to do that?

*/
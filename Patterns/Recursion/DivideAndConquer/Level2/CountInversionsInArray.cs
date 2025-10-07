using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.DivideAndConquer.Level2
{
    internal class CountInversionsInArray
    {
    }
}

/*
    Here’s a detailed **problem statement** for **Count Inversions in Array** using **Divide and Conquer**:

---

### **Problem: Count Inversions in Array**

**Problem Statement:**
Given an array of `n` integers, count the number of **inversions** in the array.

An **inversion** is a pair of indices `(i, j)` such that:

```
i < j and arr[i] > arr[j]
```

You must solve this using **divide and conquer**, achieving **O(n log n)** time complexity.

---

### **Input:**

* `arr` → an array of `n` integers

---

### **Output:**

* Returns the **total number of inversions** in the array.

---

### **Example 1:**

```
Input: arr = [2, 4, 1, 3, 5]  
Output: 3  
Explanation: The inversions are (2,1), (4,1), (4,3)
```

### **Example 2:**

```
Input: arr = [5, 4, 3, 2, 1]  
Output: 10  
Explanation: All pairs are inverted
```

---

### **Constraints:**

* 1 ≤ n ≤ 10^5
* -10^9 ≤ arr[i] ≤ 10^9

---

### **Hints / Approach:**

1. Use a **modified merge sort**:

   * Divide the array into two halves.
   * Recursively count inversions in **left** and **right** halves.
   * During **merge**, count inversions where elements in the left half are **greater than elements in the right half**.
2. **Combine counts** from left, right, and merge step to get total inversions.

---

✅ **Why this is great for D&C:**

* Combines **divide and conquer recursion** with a **merge step that also solves part of the problem**.
* Teaches **counting while merging**, a key D&C technique.

---

If you want, I can **write the full C# code for counting inversions using divide and conquer** that you can directly test.

Do you want me to do that?
 
*/
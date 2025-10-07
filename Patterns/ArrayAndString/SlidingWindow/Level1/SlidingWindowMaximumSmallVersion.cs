using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level1
{
    public class SlidingWindowMaximumSmallVersion
    {
        public SlidingWindowMaximumSmallVersion(int[] arr, int k)
        {
            int n = arr.Length - k + 1;
            int[] arrmaxele = new int[n];
            for (int i=0;i<n;i++)
            {
                //find max
                int max = arr[i];
                for (int j=i;j<i+k;j++)
                {
                    max = Math.Max(max, arr[j]);
                }
                arrmaxele[i] = max;
            }

            foreach (var item in arrmaxele)
            {
                Console.WriteLine(item);
            }
        }
    }
}

/*
Sure! Let’s create a **problem statement and explanation** for **Sliding Window Maximum (Small Version)**.

---

## **Problem: Sliding Window Maximum (Small Version)**

**Difficulty:** Medium
**Pattern:** Sliding Window (Fixed-size, Max tracking)

---

### **Problem Statement**

Given an array of integers `arr` and an integer `k`, find the **maximum element of every contiguous subarray of size `k`**.

Return the result as an array of integers, where each element represents the maximum of a subarray.

---

### **Input**

* An integer array `arr` of size `n`.
* An integer `k` (1 ≤ k ≤ n), the size of each subarray.

---

### **Output**

* An array of integers of length `n - k + 1`, where each element is the **maximum of a contiguous subarray of size `k`**.

---

### **Example 1**

```
Input: arr = [2, 1, 3, 4, 6, 3, 8, 9, 10, 12, 56], k = 4
Output: [4, 6, 6, 8, 9, 10, 12, 56]
Explanation: 
Subarrays of size 4:
[2,1,3,4] → max = 4
[1,3,4,6] → max = 6
[3,4,6,3] → max = 6
[4,6,3,8] → max = 8
[6,3,8,9] → max = 9
[3,8,9,10] → max = 10
[8,9,10,12] → max = 12
[9,10,12,56] → max = 56
```

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `-10^4 ≤ arr[i] ≤ 10^4`
* `1 ≤ k ≤ n`

---

### **Small Version Approach (Simpler, O(n\*k))**

For **practice**, you can first solve using a **nested loop**:

1. For each window of size `k`, scan all `k` elements to find the maximum.
2. Store it in the result array.

**Note:** This is **less efficient (O(n\*k))**, but good for learning the pattern.

---

### **Optimized Approach (Using Deque, O(n))**

* Use a **double-ended queue (Deque)** to track indices of potential maximum elements in the current window.
* Remove indices that are **out of the current window** or **smaller than the new element**.
* The element at the **front of the deque** is the maximum for the current window.

---

If you want, I can **write the C# “small version” solution** for this problem using the **simple sliding window (nested loop) approach** so you can practice first.

Do you want me to do that?

*/
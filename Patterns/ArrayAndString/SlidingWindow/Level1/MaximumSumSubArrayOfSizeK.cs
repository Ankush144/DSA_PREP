using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level1
{
    public class MaximumSumSubArrayOfSizeK
    {
        public MaximumSumSubArrayOfSizeK(int[] arr, int k)
        {
            //we need a window first and it's sum
            int start = 0;
            int end = k;
            int maxsum = 0;
            int lastwindowsum = 0;
            for (int i = 0;i<k;i++) lastwindowsum += arr[i];
            maxsum = lastwindowsum; //default
            while (end<arr.Length)
            {
                var windowsum = lastwindowsum - arr[start] + arr[end];
                lastwindowsum = windowsum;
                maxsum = Math.Max(maxsum, windowsum);
                end++;
                start++;
            }
            Console.WriteLine($"the max sum is {maxsum}");
        }
    }
}

/*Sure! Here’s a clear **problem statement** for **Maximum Sum Subarray of Size K**:

---

## **Problem: Maximum Sum Subarray of Size K**

**Difficulty:**Easy
* *Pattern:**Sliding Window(Fixed - size)

### **Problem Statement**

Given an array of integers `arr` and an integer `k`, find the **maximum sum of any contiguous subarray of size `k`**.

---

### **Input**

* An integer array `arr` of size `n`.
* An integer `k` (1 ≤ k ≤ n), the size of the subarray.

---

### **Output**

* A single integer, the **maximum sum** of a subarray of size `k`.

---

### **Example 1**

```
Input: arr = [2, 1, 5, 1, 3, 2], k = 3
Output: 9
Explanation: Subarray[5, 1, 3] has the maximum sum = 9
```

### **Example 2**

```
Input: arr = [2, 3, 4, 1, 5], k = 2
Output: 7
Explanation: Subarray[3, 4] has the maximum sum = 7
```

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `-10^4 ≤ arr[i] ≤ 10 ^ 4`
* `1 ≤ k ≤ n`

---

### **Hint**

Use the **sliding window** approach:

1.Compute the sum of the first `k` elements.
2. Slide the window forward by removing the first element and adding the next element.
3. Keep track of the maximum sum seen so far.

---

If you want, I can also **write the C# solution for this problem using sliding window**.

Do you want me to do that?*/

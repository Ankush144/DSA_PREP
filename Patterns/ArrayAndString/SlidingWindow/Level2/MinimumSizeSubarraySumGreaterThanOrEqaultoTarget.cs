using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level2
{
    public class MinimumSizeSubarraySumGreaterThanOrEqaultoTarget
    {
        public MinimumSizeSubarraySumGreaterThanOrEqaultoTarget(int[] arr, int target)
        {
            //find the first window start to end
            var start = 0;
            var end = 0;
            var windowsum = 0;
            var minwindowstart = -1;
            var minwindowend = -1;
            var minwindowsize = int.MaxValue;
            while (end<arr.Length)
            {
                windowsum = windowsum + arr[end];
                //shrink the window 
                while (windowsum >= target)
                {
                    var windowsize = end - start + 1;
                    if (windowsize < minwindowsize)
                    {
                        minwindowstart = start;
                        minwindowend = end;
                        minwindowsize = windowsize;
                    }
                    windowsum = windowsum - arr[start];
                    start++;
                }
                end++;
            }
            if (minwindowstart!=-1)
            {
                for (int i = minwindowstart; i <= minwindowend; i++)
                {
                    Console.Write(arr[i]);
                }
            }
            
        }
    }
}
/*Here’s the **problem statement** for **Minimum Size Subarray Sum (greater than or equal to target)**:

---

### 📝 Problem Statement:

Given an array of **positive integers** `nums` and a **positive integer** `target`, return the **minimal length** of a contiguous subarray of which the sum is **greater than or equal to** `target`.
If there is no such subarray, return `0`.

---

### 🔹 Example 1:

**Input:**

```
target = 7, nums = [2,3,1,2,4,3]
```

**Output:**

```
2
```

**Explanation:**
The subarray `[4,3]` has the minimal length under the problem constraint.

---

### 🔹 Example 2:

**Input:**

```
target = 4, nums = [1,4,4]
```

**Output:**

```
1
```

**Explanation:**
The single element `[4]` is enough.

---

### 🔹 Example 3:

**Input:**

```
target = 11, nums = [1,1,1,1,1,1,1,1]
```

**Output:**

```
0
```

**Explanation:**
No subarray sum ≥ 11 exists.

---

⚡ This is a **sliding window problem** — you expand the window with `end`, and when the sum ≥ target, shrink from `start` to minimize window length.

Would you like me to directly write the **sliding window code in C#** for this?
Here’s the **problem statement** for **Minimum Size Subarray Sum (greater than or equal to target)**:

---

### 📝 Problem Statement:

Given an array of **positive integers** `nums` and a **positive integer** `target`, return the **minimal length** of a contiguous subarray of which the sum is **greater than or equal to** `target`.
If there is no such subarray, return `0`.

---

### 🔹 Example 1:

**Input:**

```
target = 7, nums = [2,3,1,2,4,3]
```

**Output:**

```
2
```

**Explanation:**
The subarray `[4,3]` has the minimal length under the problem constraint.

---

### 🔹 Example 2:

**Input:**

```
target = 4, nums = [1,4,4]
```

**Output:**

```
1
```

**Explanation:**
The single element `[4]` is enough.

---

### 🔹 Example 3:

**Input:**

```
target = 11, nums = [1,1,1,1,1,1,1,1]
```

**Output:**

```
0
```

**Explanation:**
No subarray sum ≥ 11 exists.

---

⚡ This is a **sliding window problem** — you expand the window with `end`, and when the sum ≥ target, shrink from `start` to minimize window length.

Would you like me to directly write the **sliding window code in C#** for this?
*/
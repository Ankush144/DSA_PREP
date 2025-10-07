using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level3
{
    public class MaximumofAllSubarraysofSizeK
    {
        //minimal solution , but do it using dequeu , that is double ended queue.
        public MaximumofAllSubarraysofSizeK(int[] arr, int k)
        {
            LinkedList<int> deque = new LinkedList<int>(); // store indices
            List<int> result = new List<int>();

            for (int i = 0; i < arr.Length; i++)
            {
                // 1. Remove elements out of the current window
                if (deque.Count > 0 && deque.First.Value <= i - k) 
                {
                    deque.RemoveFirst();
                }

                // 2. Maintain decreasing order in deque
                while (deque.Count > 0 && arr[deque.Last.Value] < arr[i])
                {
                    deque.RemoveLast();
                }

                // 3. Add current element index
                deque.AddLast(i);

                // 4. The front of deque is max of current window
                if (i >= k - 1)
                {
                    result.Add(arr[deque.First.Value]);
                }
            }

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
    }
}
/*Here’s a clear problem statement for **Maximum of All Subarrays of Size K**:

---

### **Problem: Maximum of All Subarrays of Size K**

**Description:**
Given an array of integers `arr` and an integer `k`, find the maximum element of every contiguous subarray of size `k` in the array.

---

**Input:**

* An integer array `arr` of length `n`.
* An integer `k` where `1 <= k <= n`.

**Output:**

* An array (or list) of integers, where each element is the maximum of the corresponding subarray of size `k`.

---

**Example 1:**

```
Input: arr = [1, 3, -1, -3, 5, 3, 6, 7], k = 3
Output: [3, 3, 5, 5, 6, 7]

Explanation:
Subarrays of size 3:
[1, 3, -1] -> max = 3
[3, -1, -3] -> max = 3
[-1, -3, 5] -> max = 5
[-3, 5, 3] -> max = 5
[5, 3, 6] -> max = 6
[3, 6, 7] -> max = 7
```

**Example 2:**

```
Input: arr = [4, 2, 12, 3, 8, 5], k = 2
Output: [4, 12, 12, 8, 8]
```

---

**Constraints:**

* `1 <= n <= 10^5`
* `-10^9 <= arr[i] <= 10^9`
* `1 <= k <= n`

---

This problem is commonly solved using the **sliding window technique** with a **deque** for optimal `O(n)` performance.

If you want, I can also explain the **intuition and approach** step by step for this problem without giving code.

Do you want me to do that?
Here’s a clear problem statement for **Maximum of All Subarrays of Size K**:

---

### **Problem: Maximum of All Subarrays of Size K**

**Description:**
Given an array of integers `arr` and an integer `k`, find the maximum element of every contiguous subarray of size `k` in the array.

---

**Input:**

* An integer array `arr` of length `n`.
* An integer `k` where `1 <= k <= n`.

**Output:**

* An array (or list) of integers, where each element is the maximum of the corresponding subarray of size `k`.

---

**Example 1:**

```
Input: arr = [1, 3, -1, -3, 5, 3, 6, 7], k = 3
Output: [3, 3, 5, 5, 6, 7]

Explanation:
Subarrays of size 3:
[1, 3, -1] -> max = 3
[3, -1, -3] -> max = 3
[-1, -3, 5] -> max = 5
[-3, 5, 3] -> max = 5
[5, 3, 6] -> max = 6
[3, 6, 7] -> max = 7
```

**Example 2:**

```
Input: arr = [4, 2, 12, 3, 8, 5], k = 2
Output: [4, 12, 12, 8, 8]
```

---

**Constraints:**

* `1 <= n <= 10^5`
* `-10^9 <= arr[i] <= 10^9`
* `1 <= k <= n`

---

This problem is commonly solved using the **sliding window technique** with a **deque** for optimal `O(n)` performance.

If you want, I can also explain the **intuition and approach** step by step for this problem without giving code.

Do you want me to do that?


using System;
using System.Collections.Generic;

namespace Solve.SlidingWindow.Level3
{
    public class MaximumofAllSubarraysofSizeKOptimized
    {
        public MaximumofAllSubarraysofSizeKOptimized(int[] arr, int k)
        {
            if (arr.Length == 0 || k <= 0) return;

            int n = arr.Length;
            int[] maxArr = new int[n - k + 1];
            LinkedList<int> deque = new LinkedList<int>(); // stores indices
            int maxIndex = 0;

            for (int i = 0; i < n; i++)
            {
                // Remove indices that are out of the current window
                if (deque.Count > 0 && deque.First.Value <= i - k)
                    deque.RemoveFirst();

                // Remove indices whose values are less than arr[i]
                while (deque.Count > 0 && arr[deque.Last.Value] < arr[i])
                    deque.RemoveLast();

                // Add current index
                deque.AddLast(i);

                // Window has formed
                if (i >= k - 1)
                {
                    maxArr[maxIndex++] = arr[deque.First.Value];
                }
            }

            // Print result
            foreach (var val in maxArr)
                Console.Write(val + ", ");
        }
    }
}

*/
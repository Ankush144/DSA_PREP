using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level1
{
    public class AverageofAllSubarraysofSizeK
    {
        public AverageofAllSubarraysofSizeK(int[] arr, int k)
        {
            int n = arr.Length - k + 1;
            double[] averagearr = new double[n];

            var lastWindowSum = 0;
            for(int i=0;i<k;i++) lastWindowSum += arr[i];
            averagearr[0] = lastWindowSum/(double)k;

            var start = 0;
            var end = k;
            var nextWindowSum = 0;
            int averagePointer = 1;
            while (averagePointer < n && end< arr.Length)
            {
                nextWindowSum = lastWindowSum + arr[end] - arr[start];
                lastWindowSum = nextWindowSum;
                averagearr[averagePointer] = nextWindowSum / (double)k;
                averagePointer++;
                start++;
                end++;
            }

            foreach (var item in averagearr)
            {
                Console.WriteLine(item);
            }
        }
    }
}
/*Sure! Here’s a **clear problem statement** for **Average of All Subarrays of Size K**:

---

## **Problem: Average of All Subarrays of Size K**

**Difficulty:** Easy
**Pattern:** Sliding Window (Fixed-size)

---

### **Problem Statement**

Given an array of integers `arr` and an integer `k`, find the **average of all contiguous subarrays of size `k`**.

Return the result as an array of doubles/floats, where each element represents the average of a subarray.

---

### **Input**

* An integer array `arr` of size `n`.
* An integer `k` (1 ≤ k ≤ n), the size of each subarray.

---

### **Output**

* An array of doubles/floats of length `n - k + 1`, where each element is the average of a contiguous subarray of size `k`.

---

### **Example 1**

```
Input: arr = [1, 3, 2, 6, -1, 4, 1, 8, 2], k = 5
Output: [2.2, 2.8, 2.4, 3.6, 2.8]
Explanation: 
Subarrays of size 5: 
[1,3,2,6,-1] → average = 2.2
[3,2,6,-1,4] → average = 2.8
[2,6,-1,4,1] → average = 2.4
[6,-1,4,1,8] → average = 3.6
[-1,4,1,8,2] → average = 2.8
```

### **Example 2**

```
Input: arr = [2, 1, 5, 1, 3, 2], k = 3
Output: [2.6667, 2.3333, 3.0, 2.0]
```

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `-10^4 ≤ arr[i] ≤ 10^4`
* `1 ≤ k ≤ n`

---

### **Hint**

Use the **sliding window technique**:

1. Calculate the sum of the first `k` elements.
2. Slide the window forward by adding the next element and removing the first element of the previous window.
3. Divide the window sum by `k` to get the average for each subarray.

---

If you want, I can also **write the C# sliding window solution** for this problem next.

Do you want me to do that?
Sure! Here’s a **clear problem statement** for **Average of All Subarrays of Size K**:

---

## **Problem: Average of All Subarrays of Size K**

**Difficulty:** Easy
**Pattern:** Sliding Window (Fixed-size)

---

### **Problem Statement**

Given an array of integers `arr` and an integer `k`, find the **average of all contiguous subarrays of size `k`**.

Return the result as an array of doubles/floats, where each element represents the average of a subarray.

---

### **Input**

* An integer array `arr` of size `n`.
* An integer `k` (1 ≤ k ≤ n), the size of each subarray.

---

### **Output**

* An array of doubles/floats of length `n - k + 1`, where each element is the average of a contiguous subarray of size `k`.

---

### **Example 1**

```
Input: arr = [1, 3, 2, 6, -1, 4, 1, 8, 2], k = 5
Output: [2.2, 2.8, 2.4, 3.6, 2.8]
Explanation: 
Subarrays of size 5: 
[1,3,2,6,-1] → average = 2.2
[3,2,6,-1,4] → average = 2.8
[2,6,-1,4,1] → average = 2.4
[6,-1,4,1,8] → average = 3.6
[-1,4,1,8,2] → average = 2.8
```

### **Example 2**

```
Input: arr = [2, 1, 5, 1, 3, 2], k = 3
Output: [2.6667, 2.3333, 3.0, 2.0]
```

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `-10^4 ≤ arr[i] ≤ 10^4`
* `1 ≤ k ≤ n`

---

### **Hint**

Use the **sliding window technique**:

1. Calculate the sum of the first `k` elements.
2. Slide the window forward by adding the next element and removing the first element of the previous window.
3. Divide the window sum by `k` to get the average for each subarray.

---

If you want, I can also **write the C# sliding window solution** for this problem next.

Do you want me to do that?
*/
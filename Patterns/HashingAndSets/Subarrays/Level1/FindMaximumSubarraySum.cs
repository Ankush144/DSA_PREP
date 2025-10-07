using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Subarrays.Level1
{
    public class FindMaximumSubarraySum
    {
    }
}

/*
    Here’s a clear **problem statement** for `FindMaximumSubarraySum.cs`:

---

### **Problem: Find Maximum Subarray Sum (Kadane’s Algorithm)**

**Difficulty:** Easy → Medium
**Pattern:** Hashing / Arrays → Prefix Sum / Kadane's Algorithm

---

#### **Problem Statement:**

Given an integer array `arr`, find the **maximum sum of a contiguous subarray**.

Return the maximum sum as an integer.

---

#### **Example 1:**

Input:

```csharp
int[] arr = {-2,1,-3,4,-1,2,1,-5,4};
```

Output:

```
6
```

Explanation: The contiguous subarray `[4, -1, 2, 1]` has the largest sum = 6.

---

#### **Example 2:**

Input:

```csharp
int[] arr = {1, 2, 3, 4};
```

Output:

```
10
```

Explanation: The entire array is the subarray with the maximum sum.

---

#### **Constraints:**

1. `1 <= arr.Length <= 10^5`
2. `-10^4 <= arr[i] <= 10^4`

---

#### **Hints / Approach:**

* Use **Kadane’s Algorithm**:

  * Initialize `maxSoFar = arr[0]`, `maxEndingHere = arr[0]`.
  * For each element from index 1 onward:

    ```
    maxEndingHere = max(arr[i], maxEndingHere + arr[i])
    maxSoFar = max(maxSoFar, maxEndingHere)
    ```
* Time complexity: **O(n)**
* Space complexity: **O(1)**

---

If you want, I can also **draft a C# template/solution** for `FindMaximumSubarraySum.cs` ready to paste into your repo.

Do you want me to do that?
 
*/
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Solve.Patterns.ArrayAndString.Kadane.Level2
{
    public class MaximumSubarraySumAfterOneDeletion
    {
    }
}
/*
## **Problem: Maximum Subarray Sum After One Deletion**

**Description:**
Given an integer array `arr`, you can optionally **delete at most one element** from it. Find the **maximum sum of a non-empty subarray** after performing at most one deletion.

A **subarray** is a contiguous part of the array.

**Input:**

* An integer array `arr` of length `n`

**Output:**

* An integer representing the maximum subarray sum after deleting **at most one element**.

**Example 1:**

```
Input: arr = [1,-2,0,3]
Output: 4
Explanation: Delete -2 to get the subarray [1,0,3], sum = 4.
```

**Example 2:**

```
Input: arr = [1,-2,-2,3]
Output: 3
Explanation: Delete any -2 to get the subarray [3], sum = 3.
```

**Example 3:**

```
Input: arr = [-1,-1,-1,-1]
Output: -1
Explanation: Deleting does not help, choose any single element as subarray.
```

**Constraints:**

* `1 <= arr.length <= 10^5`
* `-10^4 <= arr[i] <= 10^4`

**Hint / Pattern (Kadane-based approach):**

* Use **two arrays or variables** to track:

  1. `maxEndHere[i]` → Maximum subarray sum ending at `i` **without deletion**
  2. `maxEndHereWithDel[i]` → Maximum subarray sum ending at `i` **with one deletion**
* Update formulas at each step:

  ```
  maxEndHere[i] = max(arr[i], arr[i] + maxEndHere[i-1])
  maxEndHereWithDel[i] = max(maxEndHere[i-1], maxEndHereWithDel[i-1] + arr[i])
  ```
* The answer is the **maximum value among both arrays**.

---

If you want, I can also draw a **step-by-step example with array `[1,-2,0,3]`** showing how the Kadane variables evolve so it’s crystal clear.

Do you want me to do that?
*/
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Solve.Patterns.ArrayAndString.Kadane.Level3
{
    public class MaximumSubarrayWithConstraints
    {
    }
}

/*Here’s a clear problem statement for **Maximum Subarray With Constraints** using a Kadane-style approach:

---

## **Problem: Maximum Subarray With Constraints**

**Description:**
Given an integer array `arr` of length `n` and a **constraint** function `f(subarray)`, find the **contiguous subarray** that satisfies the constraint and has the **maximum sum**.

* A **subarray** is a contiguous part of the array.
* The **constraint** can be one of the following examples:

  *Subarray length ≤ `k`
  * Maximum element in the subarray ≤ `m`
  * Subarray sum ≤ `S`
  * Subarray contains at most `x` negative numbers

**Input:**

*An integer array `arr` of length `n`
* Constraint parameters depending on the type (e.g., `k`, `m`, `S`, `x`)

**Output:**

*An integer representing the **maximum subarray sum** that satisfies the given constraint.

**Example 1 (Length Constraint):**

```
Input: arr = [1, 2, 3, 4, 5], maxLength = 3
Output: 12
Explanation: Subarray[3, 4, 5] has maximum sum 12 among subarrays of length ≤ 3.
```

**Example 2 (Sum Constraint):**

```
Input: arr = [2, 1, -1, 4], maxSum = 5
Output: 5
Explanation: Subarray[2, 1, 2] sums to 5 which is the maximum ≤ 5.
```

**Example 3 (Negative Numbers Constraint):**

```
Input: arr = [3, -1, 2, -2, 5], maxNegatives = 1
Output: 7
Explanation: Subarray[3, -1, 2, 5] has only 1 negative and maximum sum 7.
```

**Constraints:**

* `1 <= arr.length <= 10 ^ 5`
* `-10 ^ 4 <= arr[i] <= 10 ^ 4`
*Constraint parameters depend on type and are reasonable (`k <= n`, `S` ≤ 10^9, `x <= n`)

**Hint / Pattern (Kadane-style approach):**

*Start with standard Kadane algorithm: maintain `currentSum` and `maxSum`.
* While extending the subarray, **check the constraint**:

  *If constraint is violated, shrink the window from the start.
* Update `maxSum` only when the current subarray satisfies the constraint.

---

If you want, I can also **give a visual example showing step-by-step Kadane + constraint check** for a small array, so you can see exactly how it works.

Do you want me to do that?
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.Kadane.Level3
{
    public class MaximumSumCircularSubarray
    {
    }
}
/*## **Problem: Maximum Sum Circular Subarray**

**Description:**
Given a **circular integer array** `arr` of length `n` (i.e., the end of the array is connected to the start), find the **maximum sum of a non-empty subarray**.

* A **circular subarray** can wrap around the end of the array to the beginning.
* The subarray must contain **at least one element**.

**Input:**

* An integer array `arr` of length `n`.

**Output:**

* An integer representing the **maximum sum** of any subarray (circular or non-circular).

**Example 1:**

```
Input: arr = [1, -2, 3, -2]
Output: 3
Explanation: The maximum subarray sum is 3 (subarray [3]).
```

**Example 2:**

```
Input: arr = [5, -3, 5]
Output: 10
Explanation: The maximum circular subarray is [5, 5] (wraps around) with sum 10.
```

**Example 3:**

```
Input: arr = [-3, -2, -3]
Output: -2
Explanation: The maximum subarray sum is -2 (subarray [-2]).
```

**Constraints:**

* `1 <= arr.length <= 3 * 10^4`
* `-3 * 10^4 <= arr[i] <= 3 * 10^4`

**Hint / Pattern (Kadane-style approach):**

1. **Standard Kadane:** Find the maximum subarray sum **without wrapping**.
2. **Wrap-around case:** Maximum sum might include **the end and start of the array**:

   * Compute total sum of the array.
   * Subtract the **minimum subarray sum** (using Kadane on inverted values) to get the circular max sum.
3. **Answer:** Maximum of non-circular max and circular max (exclude the case where all numbers are negative for circular sum).

---

If you want, I can **draw a simple visual example showing how Kadane finds max circular subarray** so it becomes crystal clear.

Do you want me to do that?
*/
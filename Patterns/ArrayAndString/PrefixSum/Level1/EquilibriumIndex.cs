using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Solve.Patterns.ArrayAndString.PrefixSum.Level1
{
    public class EquilibriumIndex
    {
        public EquilibriumIndex(int[] arr)
        {
            var sizeOfArr =  arr.Length;
            var rightSum = 0;
            var leftSum = 0;
            int totalSum = 0;
            foreach (var num in arr)
                totalSum += num;

            for (int i=0;i<sizeOfArr;i++) 
            {
                rightSum = totalSum - arr[i] - leftSum;
                if (rightSum == leftSum)
                {
                    Console.WriteLine(i+",");
                }
                leftSum = leftSum + arr[i];
            }
        }
    }
}
/*Here’s a clear problem statement for **Equilibrium Index**:

---

### **Problem: Equilibrium Index of an Array**

**Description:**
Given an array of integers `arr`, find all indices `i` such that the **sum of elements before index `i`** is equal to the **sum of elements after index `i`**. Such an index `i` is called an **equilibrium index**.

Formally, an index `i` is an equilibrium index if:

```
arr[0] + arr[1] + ... +arr[i - 1] == arr[i + 1] + arr[i + 2] + ... +arr[n - 1]
```

**Return:**

*All equilibrium indices in the array.
* If no equilibrium index exists, return an empty list.

**Example 1:**

```text
Input: arr = [-7, 1, 5, 2, -4, 3, 0]
Output: [3, 6]
Explanation:
Index 3: sum of elements before it = -7+1+5 = -1, sum after it = -4+3+0 = -1
Index 6: sum of elements before it = -7+1+5+2+(-4)+3 = 0, sum after it = 0
```

**Example 2:**

```text
Input: arr = [1, 2, 3]
Output: []
Explanation: No index satisfies the condition
```

**Constraints:**

* `1 <= arr.length <= 10 ^ 5`
* `-10 ^ 9 <= arr[i] <= 10 ^ 9`

---

If you want, I can also explain **how to solve this efficiently using prefix sum** in O(n) time.

Do you want me to explain the solution too?
*/
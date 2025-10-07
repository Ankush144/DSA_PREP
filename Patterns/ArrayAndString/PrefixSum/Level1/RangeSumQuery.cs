using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Solve.Patterns.ArrayAndString.PrefixSum.Level1
{
    public class RangeSumQuery
    {
        public RangeSumQuery(int[] arr,int l,int r)
        {
            var sizeOfArr = arr.Length;
            var prefixSum = new int[sizeOfArr];

            prefixSum[0] = arr[0];
            for (int i = 1; i < sizeOfArr; i++)
            {
                prefixSum[i] = prefixSum[i-1] + arr[i];
            }
            //calculation
            int sum = (l > 0) ? prefixSum[r] - prefixSum[l - 1] : prefixSum[r];
            Console.WriteLine(sum.ToString());
        }
    }
}
/*Here’s a clean problem statement for **Range Sum Query**:

---

### **Problem: Range Sum Query – Immutable**

**Description:**
You are given an integer array `nums`. You need to implement a data structure that can calculate the sum of elements between two indices `i` and `j` (inclusive) efficiently.

**Implement the following:**

1. `NumArray(int[] nums)` – Constructor that initializes the object with the array `nums`.
2. `int SumRange(int i, int j)` – Returns the sum of the elements of `nums` from index `i` to `j` inclusive.

**Example:**

```text
Input:
nums = [-2, 0, 3, -5, 2, -1]
sumRange(0, 2)-> 1      // because (-2 + 0 + 3) = 1
sumRange(2, 5)-> - 1     // because (3 + -5 + 2 + -1) = -1
sumRange(0, 5)-> - 3     // because sum of all elements
```

**Constraints:**

* `0 <= i <= j < nums.length`
*Array `nums` is **immutable** after initialization.
* You should aim to answer `SumRange` queries in O(1) time after preprocessing.

---

If you want, I can **also explain the prefix sum solution** for this problem step by step, so it’s crystal clear.

Do you want me to do that?*/

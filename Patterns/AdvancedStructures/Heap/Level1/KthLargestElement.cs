using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Heap.Level1
{
    internal class KthLargestElement
    {
    }
}
/*
        Here’s a clean **problem statement** for your `KthLargestElement` class under
`Solve.Patterns.AdvancedStructures.Heap.Level1` 👇

---

## 🧩 **Problem Name:** K-th Largest Element in an Array

### **Problem Statement:**

Given an integer array `nums` and an integer `k`, return the **k-th largest element** in the array.

> Note: It is the **k-th largest element in sorted order**, not the k-th distinct element.
> Use a **Heap / Priority Queue** to solve efficiently.

---

### **Example 1:**

```text
Input: nums = [3,2,1,5,6,4], k = 2
Output: 5
Explanation: The sorted array is [1,2,3,4,5,6], the 2nd largest element is 5.
```

### **Example 2:**

```text
Input: nums = [3,2,3,1,2,4,5,5,6], k = 4
Output: 4
Explanation: The sorted array is [1,2,2,3,3,4,5,5,6], the 4th largest element is 4.
```

---

### **Constraints:**

* `1 <= k <= nums.length <= 10^5`
* `-10^4 <= nums[i] <= 10^4`

---

### **Hint / Approach:**

1. Use a **min-heap** of size `k` to keep track of the k largest elements.
2. For each element in `nums`:

   * If heap size < k → push element.
   * If heap size = k and current element > min heap → replace min element.
3. At the end, the **top of the heap** is the k-th largest element.

**Time Complexity:** O(n log k)
**Space Complexity:** O(k)

---

### ✅ **Variants / Bonus:**

* K-th smallest element
* K largest elements in a **stream** of numbers
* K closest/farthest points to origin (similar pattern)

---

I can also provide a **ready-to-use C# skeleton** for this problem using `PriorityQueue<int,int>` if you want.

Do you want me to do that next?

*/
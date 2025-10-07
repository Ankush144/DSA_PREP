using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Heap.Level2
{
    internal class FindMedianFromDataStream
    {
    }
}
/*
    Here’s a clean **problem statement** for your `FindMedianFromDataStream` class under
`Solve.Patterns.AdvancedStructures.Heap.Level2` 👇

---

## 🧩 **Problem Name:** Find Median from Data Stream

### **Problem Statement:**

Design a data structure that supports **adding numbers** from a data stream and finding the **median** of all numbers seen so far.

Implement the following methods:

1. **AddNum(num):** Add the integer `num` to the data structure.
2. **FindMedian():** Return the median of all elements added so far.

> Use **Heaps (Priority Queues)** to maintain the median efficiently.

---

### **Example 1:**

```text
Input:
addNum(1)
addNum(2)
findMedian() → 1.5
addNum(3)
findMedian() → 2.0
```

---

### **Constraints:**

* Up to `10^5` calls to `AddNum` and `FindMedian`.
* `-10^5 <= num <= 10^5`

---

### **Hint / Approach:**

1. Maintain **two heaps**:

   * **Max-heap** for the lower half of numbers
   * **Min-heap** for the upper half of numbers
2. Balance the heaps after each insertion:

   * The sizes of the heaps differ by at most 1.
3. **Median:**

   * If both heaps have same size → median = average of tops
   * Else → median = top of the larger heap

**Time Complexity:**

* AddNum: O(log n)
* FindMedian: O(1)

**Space Complexity:** O(n)

---

### ✅ **Variants / Bonus:**

* Median of a **sliding window** of size k
* Kth largest element in a data stream
* Online percentile calculations

---

I can also provide a **C# skeleton class** using `PriorityQueue` for MaxHeap/MinHeap if you want.

Do you want me to write that next?
 
*/
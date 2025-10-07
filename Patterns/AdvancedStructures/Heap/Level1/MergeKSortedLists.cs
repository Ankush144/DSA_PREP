using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Heap.Level1
{
    internal class MergeKSortedLists
    {
    }
}
/*

    Here’s a clean **problem statement** for your `MergeKSortedLists` class under
`Solve.Patterns.AdvancedStructures.Heap.Level1` 👇

---

## 🧩 **Problem Name:** Merge K Sorted Linked Lists

### **Problem Statement:**

You are given an array of `k` linked-lists, each linked list is **sorted in ascending order**.
Merge all the linked lists into **one sorted linked list** and return it.

> Use a **Heap / Priority Queue** to efficiently determine the next node to add.

---

### **Example 1:**

```text
Input: lists = [[1->4->5], [1->3->4], [2->6]]
Output: 1->1->2->3->4->4->5->6
Explanation: Merging all lists produces a single sorted list.
```

### **Example 2:**

```text
Input: lists = []
Output: []
```

### **Example 3:**

```text
Input: lists = [[]]
Output: []
```

---

### **Constraints:**

* `k == lists.length`
* `0 <= k <= 10^4`
* `0 <= Node.val <= 10^4`
* Total number of nodes ≤ 10^5

---

### **Hint / Approach:**

1. Use a **min-heap (priority queue)** to always select the smallest current node among all k lists.
2. Steps:

   * Push the **head of each list** into the heap.
   * While heap is not empty:

     * Pop the smallest node, attach to merged list.
     * If the popped node has a next node, push it into the heap.
3. **Time Complexity:** O(N log k) where N is total nodes
4. **Space Complexity:** O(k) for heap

---

### ✅ **Variants / Bonus:**

* Merge K **sorted arrays** instead of linked lists
* Streaming version: merge **infinite sorted streams**

---

I can also provide a **ready-to-use C# skeleton** for this problem using `PriorityQueue<ListNode,int>` if you want.

Do you want me to write that next?
 
*/
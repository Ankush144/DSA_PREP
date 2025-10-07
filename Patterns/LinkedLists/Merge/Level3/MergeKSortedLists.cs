using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.Merge.Level3
{
    internal class MergeKSortedLists
    {
    }
}
/*
    Here’s a clear **problem statement** for your `MergeKSortedLists` class in **Linked Lists → Merge → Level 3**:

---

## **Problem Name:** Merge K Sorted Linked Lists

### **Problem Statement:**

You are given an array of `k` **linked lists**, each sorted in **ascending order**.

* Merge all the linked lists into **one sorted linked list** and return its head.
* Aim for an **efficient solution** (better than repeatedly merging two lists at a time).

---

### **Example 1:**

```
Input: lists = [
  1->4->5,
  1->3->4,
  2->6
]
Output: 1->1->2->3->4->4->5->6
Explanation:
- Merge all lists into a single sorted list.
```

### **Example 2:**

```
Input: lists = []
Output: []
```

### **Example 3:**

```
Input: lists = [[]]
Output: []
```

---

### **Constraints:**

* `k == lists.length`
* `0 <= k <= 10^4`
* `0 <= Node.val <= 10^5`
* Sum of all nodes across all lists ≤ 10^5

---

### **Hint / Approach:**

1. **Brute-force:**

   * Merge lists one by one → O(k * n)
2. **Optimized:**

   * Use a **min-heap / priority queue** to always extract the smallest node → O(n log k)
   * Or use **divide & conquer**: repeatedly merge pairs of lists → O(n log k)

**Time Complexity:** O(n log k), where n is total number of nodes
**Space Complexity:** O(k) for heap

---

✅ **Tip for Interviews:**

* Classic **linked list + heap / divide & conquer** problem
* Variants include:

  * Merge **arrays instead of lists**
  * Merge **streams of sorted data**
  * Merge **with additional constraints** (remove duplicates, skip nodes, etc.)

---

I can also **write a ready-to-use C# solution skeleton using heap or divide & conquer** for `MergeKSortedLists` for direct practice.

Do you want me to do that?
 
*/
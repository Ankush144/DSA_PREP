using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.Merge.Level2
{
    internal class SortALinkedListMergeSort
    {
    }
}
/*
    Here’s a clear **problem statement** for your `SortALinkedListMergeSort` class in **Linked Lists → Merge → Level 2**:

---

## **Problem Name:** Sort a Linked List (Merge Sort)

### **Problem Statement:**

Given the **head of a singly linked list**, sort the list in **ascending order** and **return the sorted list**.

* You must implement an **efficient O(n log n) solution**, which is typically done using **merge sort**.
* You should **not convert the linked list to an array**; instead, sort the list **in-place** using linked list operations.

---

### **Example 1:**

```
Input: head = 4->2->1->3
Output: 1->2->3->4
```

### **Example 2:**

```
Input: head = -1->5->3->4->0
Output: -1->0->3->4->5
```

---

### **Constraints:**

* Number of nodes in the list: `[0, 5 * 10^4]`
* `-10^5 <= Node.val <= 10^5`

---

### **Hint / Approach:**

1. Use **merge sort on a linked list**:

   * **Base case:** 0 or 1 node → already sorted
   * **Split** the list into two halves using **fast & slow pointers**
   * **Recursively sort** each half
   * **Merge** the two sorted halves

2. **Merging two sorted linked lists** can be done using **dummy head + two pointers**

**Time Complexity:** O(n log n)
**Space Complexity:** O(log n) recursion stack

---

✅ **Tip for Interviews:**

* Classic **linked list merge sort** problem
* Variants include:

  * Sort **k sorted linked lists**
  * Sort **list with random access constraints**
  * Sort **list using bottom-up iterative merge sort**

---

I can also **write a ready-to-use C# merge sort skeleton** for `SortALinkedListMergeSort` if you want to practice directly.

Do you want me to do that?
 
*/
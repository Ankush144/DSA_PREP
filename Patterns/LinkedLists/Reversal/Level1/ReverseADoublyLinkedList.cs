using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.Reversal.Level1
{
    internal class ReverseADoublyLinkedList
    {
    }
}
/*
    Here’s a clear **problem statement** for your `ReverseADoublyLinkedList` class in **Linked Lists → Reversal → Level 1**:

---

## **Problem Name:** Reverse a Doubly Linked List

### **Problem Statement:**

Given the **head of a doubly linked list**, reverse the list **in-place** and return the **new head**.

* Each node has:

  * `val` → value of the node
  * `next` → pointer to the next node
  * `prev` → pointer to the previous node

* After reversing, the **head becomes the tail** and vice versa.

---

### **Example 1:**

```
Input: 1 <-> 2 <-> 3 <-> 4
Output: 4 <-> 3 <-> 2 <-> 1
```

### **Example 2:**

```
Input: 1
Output: 1
```

---

### **Constraints:**

* Number of nodes: `[0, 500]`
* Node values: `-100 <= val <= 100`

---

### **Hint / Approach:**

1. Traverse the list node by node.
2. For each node, **swap `next` and `prev` pointers**.
3. After traversal, the **last node becomes the new head**.

**Time Complexity:** O(n)
**Space Complexity:** O(1)

---

✅ **Tip for Interviews:**

* Classic **doubly linked list reversal** problem
* Variants include:

  * Reverse a **sublist of doubly linked list**
  * Reverse **k nodes at a time**
  * Reverse **singly linked list** (simpler)

---

I can also **write a ready-to-use C# in-place reversal skeleton** for `ReverseADoublyLinkedList` if you want to start coding directly.

Do you want me to do that?
 
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.Reversal.Level3
{
    internal class ReverseLinkedListWithRandomPointers
    {
    }
}
/*
    Here’s a clear **problem statement** for your `ReverseLinkedListWithRandomPointers` class in **Linked Lists → Reversal → Level 3**:

---

## **Problem Name:** Reverse a Linked List with Random Pointers

### **Problem Statement:**

You are given the **head of a singly linked list**, where each node has two pointers:

* `next` → points to the next node in the list
* `random` → points to any node in the list or `null`

Your task is to **reverse the linked list in-place** **while preserving the random pointers**.

* After reversal:

  * The first node becomes the last, the last becomes the first.
  * The `random` pointers must still point to the **same logical nodes as before**.

---

### **Example 1:**

```
Input: head = [1->2->3], random pointers = [1.random->3, 2.random->1, 3.random->2]
Output: Reversed list: 3->2->1, random pointers preserved
```

### **Example 2:**

```
Input: head = [1], random = [1.random->null]
Output: 1, random pointer unchanged
```

---

### **Constraints:**

* Number of nodes: `[0, 1000]`
* Node values: `-10^4 <= Node.val <= 10^4`
* Random pointers can be `null` or point to any node in the list

---

### **Hint / Approach:**

1. **Reverse the `next` pointers** as in a normal linked list reversal.
2. Since `random` pointers point to nodes themselves (not positions), **no changes are needed** for `random`.
3. Optionally, handle any **deep copy variant** if needed for interviews:

   * Copy nodes → interleave → set randoms → separate → reverse

**Time Complexity:** O(n)
**Space Complexity:** O(1) (if reversing in-place)

---

✅ **Tip for Interviews:**

* Classic **linked list with extra pointers** problem
* Variants include:

  * Copy list with random pointer
  * Reverse **doubly linked list with random pointers**
  * Reorder **linked list while preserving randoms**

---

I can also **write a ready-to-use C# skeleton** for `ReverseLinkedListWithRandomPointers` that reverses `next` while keeping `random` pointers intact.

Do you want me to do that?
 
*/
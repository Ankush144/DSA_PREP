using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.Reversal.Level3
{
    internal class ReorderList
    {
    }
}
/*
    Here’s a clear **problem statement** for your `ReorderList` class in **Linked Lists → Reversal → Level 3**:

---

## **Problem Name:** Reorder List

### **Problem Statement:**

Given the **head of a singly linked list**, reorder the list to follow this specific pattern:

```
L0 → Ln → L1 → Ln-1 → L2 → Ln-2 → …
```

* You must **reorder the list in-place** without modifying the values of the nodes.

---

### **Example 1:**

```
Input: 1->2->3->4
Output: 1->4->2->3
```

### **Example 2:**

```
Input: 1->2->3->4->5
Output: 1->5->2->4->3
```

---

### **Constraints:**

* Number of nodes: `[1, 5000]`
* `1 <= Node.val <= 1000`

---

### **Hint / Approach:**

1. **Find the middle node** using **fast & slow pointers**.
2. **Reverse the second half** of the list.
3. **Merge the two halves** by alternating nodes:

   * First node from first half → first node from second half → next node from first half → next from second half → …

**Time Complexity:** O(n)
**Space Complexity:** O(1)

---

✅ **Tip for Interviews:**

* Classic **linked list reorder problem**
* Variants include:

  * Reorder based on **even-odd positions**
  * Reorder into **zig-zag pattern**
  * Reorder **doubly linked list**

---

I can also **write a ready-to-use C# skeleton** for `ReorderList` that finds the middle, reverses the second half, and merges the two halves.

Do you want me to do that?
 
*/
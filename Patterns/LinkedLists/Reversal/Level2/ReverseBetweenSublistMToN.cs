using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.Reversal.Level2
{
    internal class ReverseBetweenSublistMToN
    {
    }
}
/*
    Here’s a clear **problem statement** for your `ReverseBetweenSublistMToN` class in **Linked Lists → Reversal → Level 2**:

---

## **Problem Name:** Reverse a Linked List Between Positions `m` and `n`

### **Problem Statement:**

Given the **head of a singly linked list** and two integers `m` and `n` (`1 ≤ m ≤ n ≤ length of list`), reverse the nodes of the list **from position `m` to `n` in-place** and return the head of the modified list.

* Positions are **1-indexed**.
* Only reverse the nodes between `m` and `n`.

---

### **Example 1:**

```
Input: head = 1->2->3->4->5, m = 2, n = 4
Output: 1->4->3->2->5
Explanation: The sublist 2->3->4 is reversed to 4->3->2
```

### **Example 2:**

```
Input: head = 1->2->3, m = 1, n = 3
Output: 3->2->1
```

---

### **Constraints:**

* Number of nodes: `[1, 500]`
* Node values: `-100 <= Node.val <= 100`
* `1 ≤ m ≤ n ≤ length of list`

---

### **Hint / Approach:**

1. Use a **dummy node** to handle edge cases where `m = 1`.
2. Traverse to the node **just before position `m`** (`prevM`).
3. Reverse the sublist from `m` to `n` **iteratively**.
4. Connect the **reversed sublist** back to the list:

   * `prevM.next = newHeadOfSublist`
   * `tailOfSublist.next = nodeAfterN`

**Time Complexity:** O(n)
**Space Complexity:** O(1)

---

✅ **Tip for Interviews:**

* Classic **sublist reversal** problem
* Variants include:

  * Reverse **every k nodes**
  * Reverse **between multiple sublists**
  * Reverse **doubly linked list sublist**

---

I can also **write a ready-to-use C# iterative solution skeleton** for `ReverseBetweenSublistMToN` for practice.

Do you want me to do that?
 
*/
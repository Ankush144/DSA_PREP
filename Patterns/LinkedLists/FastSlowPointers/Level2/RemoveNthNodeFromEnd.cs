using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.FastSlowPointers.Level2
{
    internal class RemoveNthNodeFromEnd
    {
    }
}
/*
     Here’s a clear, interview-ready problem statement for **Remove Nth Node From End of Linked List**:

---

## **Problem Name:** Remove Nth Node From End of Linked List

### **Problem Statement:**

Given the head of a singly linked list and an integer `n`, remove the **nth node from the end of the list** and return the **head of the modified list**.

* You must solve this in **one pass** using **O(1) extra space**.

---

### **Example 1:**

```
Input: head = [1 -> 2 -> 3 -> 4 -> 5], n = 2
Output: [1 -> 2 -> 3 -> 5]
Explanation: The 2nd node from the end is 4, which is removed.
```

### **Example 2:**

```
Input: head = [1], n = 1
Output: []
Explanation: The list becomes empty after removing the only node.
```

### **Example 3:**

```
Input: head = [1 -> 2], n = 1
Output: [1]
Explanation: Remove the last node.
```

---

### **Constraints:**

* The number of nodes in the list is in the range `[1, 10^5]`.
* `1 <= n <= size of the list`

---

### **Follow-up / Hint:**

* Use **two pointers** (fast and slow).

  * Move fast pointer `n` steps ahead.
  * Then move both fast and slow pointers together until fast reaches the end.
  * Slow pointer will point to the node **before the one to remove**.

---

If you want, I can continue and give the **problem statement for Find Start of Cycle in Linked List**, so we have **all Fast/Slow Pointer problems** completed.

Do you want me to do that?

*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.FastSlowPointers.Level1
{
    internal class DetectCycleInLinkedList
    {
    }
}

/*
    Here’s a clear, interview-ready problem statement for **Detect Cycle in Linked List**:

---

## **Problem Name:** Detect Cycle in Linked List

### **Problem Statement:**

Given the head of a singly linked list, determine if the linked list contains a cycle.

A **cycle** exists if you can traverse the linked list and revisit the same node again by continuously following the `next` pointers.

Return `true` if there is a cycle, otherwise return `false`.

---

### **Example 1:**

```
Input: head = [3 -> 2 -> 0 -> -4], pos = 1
Output: true
Explanation: There is a cycle in the linked list, where the tail connects to the 2nd node (0-indexed).
```

### **Example 2:**

```
Input: head = [1 -> 2], pos = 0
Output: true
Explanation: The tail connects back to the first node, forming a cycle.
```

### **Example 3:**

```
Input: head = [1], pos = -1
Output: false
Explanation: No cycle exists in the linked list.
```

---

### **Constraints:**

* The number of nodes in the list is in the range `[0, 10^4]`.
* `-10^5 <= Node.val <= 10^5`
* `pos` is `-1` if there is no cycle, or the 0-indexed position where the tail connects to form a cycle.

---

### **Follow-up:**

Can you solve it using **O(1) (constant) memory**?

---

If you want, I can also write a **clean C# or Python solution using Fast/Slow Pointers** for this problem next.

Do you want me to do that?

 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.FastSlowPointers.Level3
{
    internal class FindStartOfCycleInLinkedList
    {
    }
}
/*
     Here’s a clear, interview-ready problem statement for **Find Start of Cycle in Linked List**:

---

## **Problem Name:** Find Start of Cycle in Linked List

### **Problem Statement:**

Given the head of a singly linked list, **if there is a cycle**, return the node where the cycle **begins**.

* If there is **no cycle**, return `null`.
* **Do not modify the linked list**.
* A cycle exists if you can follow the `next` pointers and revisit the same node.

---

### **Example 1:**

```
Input: head = [3 -> 2 -> 0 -> -4], pos = 1
Output: Node with value 2
Explanation: The tail connects to the 2nd node (0-indexed). The cycle starts at node 2.
```

### **Example 2:**

```
Input: head = [1 -> 2], pos = 0
Output: Node with value 1
Explanation: The tail connects to the first node, forming a cycle starting at node 1.
```

### **Example 3:**

```
Input: head = [1], pos = -1
Output: null
Explanation: No cycle exists.
```

---

### **Constraints:**

* The number of nodes in the list is in the range `[0, 10^4]`.
* `-10^5 <= Node.val <= 10^5`
* `pos` is `-1` if there is no cycle, otherwise it is the **0-indexed position** where the tail connects.

---

### **Follow-up / Hint:**

* Can you solve it using **O(1) space**?
* Use **Floyd’s Tortoise and Hare (Fast/Slow pointers)**:

  1. Detect the cycle first.
  2. Reset one pointer to head.
  3. Move both pointers one step at a time; they will meet at the **cycle start node**.

---

If you want, I can now **compile all Fast/Slow Pointer problem statements together** into a **single ready-to-study sheet**, so you have all of them in one place for interviews.

Do you want me to do that?

*/
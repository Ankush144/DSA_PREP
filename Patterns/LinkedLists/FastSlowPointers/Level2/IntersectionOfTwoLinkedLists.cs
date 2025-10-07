using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.FastSlowPointers.Level2
{
    internal class IntersectionOfTwoLinkedLists
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Intersection of Two Linked Lists**:

---

## **Problem Name:** Intersection of Two Linked Lists

### **Problem Statement:**

Given the heads of two singly linked lists, **headA** and **headB**, return the node at which the two lists **intersect**.

* If the two linked lists have no intersection at all, return `null`.
* The intersection is defined **by reference**, not by value. That is, if two nodes are the exact same node in memory, they are considered intersecting.

---

### **Example 1:**

```
Input: 
List A: 4 -> 1 -> 8 -> 4 -> 5
List B: 5 -> 0 -> 1 -> 8 -> 4 -> 5
Output: Node with value 8
Explanation: The two lists intersect at node 8.
```

### **Example 2:**

```
Input:
List A: 2 -> 6 -> 4
List B: 1 -> 5
Output: null
Explanation: The two lists do not intersect.
```

---

### **Constraints:**

* The number of nodes in both lists is in the range `[0, 10^4]`.
* `1 <= Node.val <= 10^5`
* Lists may be empty.

---

### **Follow-up / Hint:**

* Can you solve it in **O(n + m)** time and **O(1) memory**?
* Hint: Use **two pointers** traversing both lists, switching heads when reaching the end.

---

If you want, I can continue and write **all Fast/Slow Pointer problem statements** (Detect Cycle, Find Start of Cycle, Palindrome Linked List, Remove Nth Node) in this same structured format, so you have a **complete ready-to-study sheet**.

Do you want me to do that?
 
*/
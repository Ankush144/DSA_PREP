using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.Reversal.Level2
{
    internal class ReverseNodesInKGroup
    {
    }
}
/*
    Here’s a clear **problem statement** for your `ReverseNodesInKGroup` class in **Linked Lists → Reversal → Level 2**:

---

## **Problem Name:** Reverse Nodes in k-Group

### **Problem Statement:**

Given the **head of a singly linked list** and an integer `k`, reverse the nodes of the list **k at a time** and return the modified list.

* `k` is a positive integer and is less than or equal to the length of the linked list.
* Nodes that are **not a multiple of k at the end** should **remain as-is**.
* You may **not alter the values in the nodes**, only nodes themselves may be changed.

---

### **Example 1:**

```
Input: head = 1->2->3->4->5, k = 2
Output: 2->1->4->3->5
Explanation: Reverse every 2 nodes.
```

### **Example 2:**

```
Input: head = 1->2->3->4->5, k = 3
Output: 3->2->1->4->5
Explanation: Reverse first 3 nodes, last 2 nodes remain as-is.
```

---

### **Constraints:**

* Number of nodes: `[1, 5000]`
* `0 <= Node.val <= 1000`
* `1 <= k <= length of list`

---

### **Hint / Approach:**

1. Use a **dummy node** to simplify edge cases.
2. Count the number of nodes and reverse **groups of k nodes** iteratively:

   * For each group:

     * Reverse k nodes using **standard sublist reversal**
     * Connect the reversed group to the previous part of the list
3. Continue until fewer than k nodes remain.

**Time Complexity:** O(n)
**Space Complexity:** O(1)

---

✅ **Tip for Interviews:**

* Classic **linked list reversal in groups** problem
* Variants include:

  * Recursive solution
  * Reverse **odd/even positioned nodes**
  * Reverse **every k nodes in a circular linked list**

---

I can also **write a ready-to-use C# skeleton** for `ReverseNodesInKGroup` for immediate practice.

Do you want me to do that?
 
 
*/
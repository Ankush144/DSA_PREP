using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.Reversal.Level2
{
    internal class PalindromeLinkedList
    {
    }
}
/*
    Here’s a clear **problem statement** for your `PalindromeLinkedList` class in **Linked Lists → Reversal → Level 2**:

---

## **Problem Name:** Palindrome Linked List

### **Problem Statement:**

Given the **head of a singly linked list**, determine if the linked list is a **palindrome**.

* A linked list is a palindrome if the sequence of node values reads the same **forward and backward**.
* Try to solve it with **O(n) time** and **O(1) space** (i.e., in-place).

---

### **Example 1:**

```
Input: 1 -> 2 -> 2 -> 1
Output: true
```

### **Example 2:**

```
Input: 1 -> 2
Output: false
```

---

### **Constraints:**

* Number of nodes: `[1, 10^5]`
* `0 <= Node.val <= 9`

---

### **Hint / Approach:**

**Optimal Approach (O(n) time, O(1) space):**

1. Find the **middle of the linked list** using **fast & slow pointers**.
2. **Reverse the second half** of the linked list.
3. Compare the **first half** with the **reversed second half**.
4. Optional: Restore the second half to its original order (good practice for interviews).

**Time Complexity:** O(n)
**Space Complexity:** O(1)

---

✅ **Tip for Interviews:**

* Classic **linked list + two pointers + reversal** problem
* Variants include:

  * Check **palindrome for doubly linked list**
  * Palindrome with **integer values in the nodes**
  * Find the **longest palindromic sublist**

---

I can also **write a ready-to-use C# skeleton** that finds the middle, reverses the second half, and checks for palindrome for `PalindromeLinkedList`.

Do you want me to do that?
 
*/
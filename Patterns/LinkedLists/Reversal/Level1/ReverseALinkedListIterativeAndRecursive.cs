using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.Reversal.Level1
{
    internal class ReverseALinkedListIterativeAndRecursive
    {
    }
}
/*
    Here’s a clear **problem statement** for your `ReverseALinkedListIterativeAndRecursive` class in **Linked Lists → Reversal → Level 1**:

---

## **Problem Name:** Reverse a Singly Linked List (Iterative & Recursive)

### **Problem Statement:**

Given the **head of a singly linked list**, reverse the list and return the **new head**.

* You should be able to implement it using **both iterative and recursive approaches**.

---

### **Example 1:**

```
Input: 1 -> 2 -> 3 -> 4 -> 5
Output: 5 -> 4 -> 3 -> 2 -> 1
```

### **Example 2:**

```
Input: 1 -> 2
Output: 2 -> 1
```

### **Example 3:**

```
Input: null
Output: null
```

---

### **Constraints:**

* Number of nodes: `[0, 5000]`
* Node values: `-100 <= val <= 100`

---

### **Hint / Approach:**

#### **Iterative Approach:**

1. Initialize `prev = null` and `curr = head`.
2. Traverse the list:

   * Save `next = curr.next`
   * `curr.next = prev`
   * Move `prev = curr` and `curr = next`
3. Return `prev` as the new head

#### **Recursive Approach:**

1. Base case: `head == null || head.next == null` → return `head`
2. Recur for `head.next`
3. `head.next.next = head`, `head.next = null`
4. Return the new head from recursion

**Time Complexity:** O(n)
**Space Complexity:**

* Iterative: O(1)
* Recursive: O(n) recursion stack

---

✅ **Tip for Interviews:**

* Classic **singly linked list reversal** problem
* Variants include:

  * Reverse a **sublist** (between positions m and n)
  * Reverse **k nodes at a time**
  * Reverse a **circular linked list**

---

I can also **write a ready-to-use C# class with both iterative and recursive methods implemented** for `ReverseALinkedListIterativeAndRecursive` for practice.

Do you want me to do that?
 
*/
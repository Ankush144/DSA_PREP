using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.Merge.Level2
{
    internal class AddTwoNumbersDigitWiseLinkedList
    {
    }
}
/*
    Here’s a clear **problem statement** for your `AddTwoNumbersDigitWiseLinkedList` class in **Linked Lists → Merge → Level 2**:

---

## **Problem Name:** Add Two Numbers (Digit-Wise Linked List)

### **Problem Statement:**

You are given **two non-empty singly linked lists** `l1` and `l2` representing **two non-negative integers**.

* The digits are stored in **reverse order**, and each node contains a **single digit**.
* Add the two numbers and **return the sum as a linked list** in the same reverse order.
* You may assume the two numbers **do not contain any leading zero**, except the number 0 itself.

---

### **Example 1:**

```
Input: l1 = 2->4->3, l2 = 5->6->4
Output: 7->0->8
Explanation: 342 + 465 = 807
```

### **Example 2:**

```
Input: l1 = 0, l2 = 0
Output: 0
```

### **Example 3:**

```
Input: l1 = 9->9->9->9->9->9->9, l2 = 9->9->9->9
Output: 8->9->9->9->0->0->0->1
Explanation: 9999999 + 9999 = 10009998
```

---

### **Constraints:**

* The number of nodes in each linked list is in the range `[1, 100]`
* `0 <= Node.val <= 9`

---

### **Hint / Approach:**

1. Use **two pointers**, one for each list.
2. Initialize a **carry = 0**.
3. Traverse both lists:

   * Sum the corresponding digits + carry
   * Update carry = sum / 10
   * Node value = sum % 10
4. If carry remains after traversal, add a new node with carry

**Time Complexity:** O(max(n, m))
**Space Complexity:** O(max(n, m)) for the new list

---

✅ **Tip for Interviews:**

* Classic **linked list addition problem**
* Variants include:

  * Numbers stored in **forward order**
  * Add **multiple numbers**
  * Add **without modifying input lists**

---

I can also **write a ready-to-use C# iterative and recursive skeleton** for `AddTwoNumbersDigitWiseLinkedList` for immediate practice.

Do you want me to do that?
 
*/
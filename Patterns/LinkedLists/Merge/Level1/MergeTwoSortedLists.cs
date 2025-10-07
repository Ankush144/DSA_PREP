using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.Merge.Level1
{
    internal class MergeTwoSortedLists
    {
    }
}
/*
    Here’s a clear **problem statement** for your `MergeTwoSortedLists` class in **Linked Lists → Merge → Level 1**:

---

## **Problem Name:** Merge Two Sorted Lists

### **Problem Statement:**

Given two **sorted singly linked lists** `l1` and `l2`, merge them into a **single sorted linked list**.

* Return the head of the merged linked list.
* The merged list should be made by **splicing together the nodes** of the given lists (do **not** create new nodes if possible).

---

### **Example 1:**

```
Input: l1 = 1->2->4, l2 = 1->3->4
Output: 1->1->2->3->4->4
```

### **Example 2:**

```
Input: l1 = [], l2 = []
Output: []
```

### **Example 3:**

```
Input: l1 = [], l2 = 0->1
Output: 0->1
```

---

### **Constraints:**

* The number of nodes in both lists is in the range `[0, 50]`
* `-100 <= Node.val <= 100`
* Both `l1` and `l2` are sorted in **non-decreasing order**

---

### **Hint / Approach:**

1. Use **two pointers**, one for each list.
2. Compare nodes, append the smaller one to the merged list.
3. Move the pointer in the list from which you took the node.
4. Continue until both lists are exhausted.

**Time Complexity:** O(n + m), where n and m are the lengths of the lists
**Space Complexity:** O(1) (if merging in-place)

---

✅ **Tip for Interviews:**

* Classic **merge two sorted linked lists** problem
* Variants include:

  * Merge k sorted lists
  * Merge lists recursively
  * Merge lists with additional constraints (remove duplicates, skip nodes, etc.)

---

I can also **write a ready-to-use C# iterative and recursive skeleton** for `MergeTwoSortedLists` if you want to start coding directly.

Do you want me to do that?
 
*/
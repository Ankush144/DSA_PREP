using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.LinkedLists.Merge.Level2
{
    internal class PartitionListAroundAValueX
    {
    }
}
/*
    Here’s a clear **problem statement** for your `PartitionListAroundAValueX` class in **Linked Lists → Merge → Level 2**:

---

## **Problem Name:** Partition List Around a Value `x`

### **Problem Statement:**

Given a **singly linked list** `head` and a value `x`, **partition the list** such that:

* All nodes with values **less than `x`** come **before** nodes with values **greater than or equal to `x`**.
* The **original relative order** of the nodes in each partition **should be preserved**.

Return the **head of the new partitioned list**.

---

### **Example 1:**

```
Input: head = 1->4->3->2->5->2, x = 3
Output: 1->2->2->4->3->5
Explanation:
- Nodes < 3: 1, 2, 2
- Nodes >= 3: 4, 3, 5
- Preserve relative order in each partition
```

### **Example 2:**

```
Input: head = 2->1, x = 2
Output: 1->2
```

---

### **Constraints:**

* Number of nodes in the list: `[0, 200]`
* `-100 <= Node.val <= 100`

---

### **Hint / Approach:**

1. Maintain **two dummy heads**:

   * One for nodes `< x`
   * One for nodes `>= x`
2. Traverse the original list and **append nodes** to the corresponding partition list
3. Connect the `< x` list to the `>= x` list
4. Return the head of the `< x` list

**Time Complexity:** O(n)
**Space Complexity:** O(1)

---

✅ **Tip for Interviews:**

* Classic **linked list partitioning** problem
* Variants include:

  * Partition around **multiple values**
  * Partition into **k partitions**
  * Maintain **relative order** vs **not maintaining order**

---

I can also **write a ready-to-use C# skeleton** for `PartitionListAroundAValueX` using dummy nodes for immediate coding practice.

Do you want me to do that?
 
*/
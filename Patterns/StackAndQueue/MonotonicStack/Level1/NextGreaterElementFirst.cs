using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.MonotonicStack.Level1
{
    internal class NextGreaterElementFirst
    {
    }
}
/*
Here’s a clear, interview-ready problem statement for **Next Greater Element I**:

---

## **Problem Name:** Next Greater Element I

### **Problem Statement:**

You are given **two integer arrays** `nums1` and `nums2` with **no duplicate elements**, where `nums1` is a subset of `nums2`.

* For each element in `nums1`, find the **next greater element** in `nums2`.
* The **next greater element** of an element `x` in `nums2` is the **first greater element to its right** in `nums2`.
* If there is **no next greater element**, return `-1`.

Return an array of the **next greater elements** for all elements in `nums1`.

---

### **Example 1:**

```
Input: nums1 = [4,1,2], nums2 = [1,3,4,2]
Output: [-1,3,-1]
Explanation:
- Next greater element for 4 in nums2 is -1
- Next greater element for 1 in nums2 is 3
- Next greater element for 2 in nums2 is -1
```

### **Example 2:**

```
Input: nums1 = [2,4], nums2 = [1,2,3,4]
Output: [3,-1]
Explanation:
- Next greater element for 2 is 3
- Next greater element for 4 is -1
```

---

### **Constraints:**

* `1 <= nums1.length <= nums2.length <= 1000`
* `0 <= nums1[i], nums2[i] <= 10^4`
* `nums1` and `nums2` **have no duplicate elements**
* `nums1` is a **subset of nums2**

---

### **Follow-up / Hint:**

* Solve in **O(n) time** using a **monotonic stack**:

  1. Traverse `nums2` and maintain a **decreasing stack**.
  2. When a new number is greater than the top of the stack, **pop from the stack** and map it as the next greater element.
  3. Use a **hash map** to store next greater elements for quick lookup for `nums1`.

---

If you want, I can continue with **Next Greater Element II**, so you’ll have **all monotonic stack “next greater/smaller” problems** ready in one sheet.

Do you want me to do that?
 
*/
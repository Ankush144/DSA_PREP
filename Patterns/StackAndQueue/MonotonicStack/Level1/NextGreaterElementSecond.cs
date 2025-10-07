using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.MonotonicStack.Level1
{
    internal class NextGreaterElementSecond
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Next Greater Element II**:

---

## **Problem Name:** Next Greater Element II

### **Problem Statement:**

Given a **circular integer array** `nums` (the next element of the last element is the first element), return an array `result` where:

* `result[i]` is the **next greater element** of `nums[i]`.
* The **next greater element** of an element `x` is the **first greater element to its right** in the array, considering the array is circular.
* If there is **no next greater element**, return `-1`.

---

### **Example 1:**

```
Input: nums = [1,2,1]
Output: [2,-1,2]
Explanation: 
- Next greater element for 1 is 2
- Next greater element for 2 is -1 (no greater element)
- Next greater element for 1 is 2 (circular)
```

### **Example 2:**

```
Input: nums = [3,8,4,1,2]
Output: [8,-1,8,2,3]
```

---

### **Constraints:**

* `1 <= nums.length <= 10^4`
* `-10^9 <= nums[i] <= 10^9`

---

### **Follow-up / Hint:**

* Solve in **O(n) time** using a **monotonic stack**:

  1. Traverse the array **twice** to simulate circular behavior.
  2. Maintain a **decreasing stack** of indices.
  3. Pop from the stack when the current element is **greater than the top** and set it as the next greater element.

---

If you want, I can continue with **all remaining Monotonic Stack problems** (Daily Temperatures, Trapping Rain Water, Largest Rectangle in Histogram, Max Sliding Window), so you’ll have a **complete monotonic stack roadmap** for interviews.

Do you want me to do that?
 
*/
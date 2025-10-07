using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.ExpressionProblems.Level1
{
    public class MinStack
    {
    }
}
/*
  Here’s a clear, interview-ready problem statement for **Min Stack**:

---

## **Problem Name:** Min Stack

### **Problem Statement:**

Design a stack that supports the following operations **in constant time** (`O(1)`):

1. `push(x)` – Push element `x` onto the stack.
2. `pop()` – Removes the element on the top of the stack.
3. `top()` – Get the top element.
4. `getMin()` – Retrieve the **minimum element** in the stack.

---

### **Example 1:**

```
Input:
MinStack minStack = new MinStack();
minStack.push(-2);
minStack.push(0);
minStack.push(-3);
minStack.getMin(); // returns -3
minStack.pop();
minStack.top();    // returns 0
minStack.getMin(); // returns -2
```

---

### **Constraints:**

* `-2^31 <= x <= 2^31 - 1`
* At most `3 * 10^4` calls will be made to `push`, `pop`, `top`, and `getMin`.
* All operations must run in **O(1) time**.

---

### **Follow-up / Hint:**

* Use **two stacks**:

  1. **Normal stack** to store all elements.
  2. **Min stack** to store the current minimum at each level.
* Push and pop **both stacks together** to maintain the minimum.
* Alternative: Store a **pair of value + current min** in a single stack.

---

If you want, I can now continue with **all Expression Problems problem statements** like **Valid Parentheses, Evaluate RPN, Basic Calculator**, so you have a **ready-to-study sheet for Expression/Stack problems**.

Do you want me to do that?
   
*/
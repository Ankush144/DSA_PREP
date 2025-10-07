using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.ExpressionProblems.Level2
{
    public class BasicCalculatorSecond
    {
    }
}
/*
     Here’s a clear, interview-ready problem statement for **Basic Calculator II**:

---

## **Problem Name:** Basic Calculator II

### **Problem Statement:**

Given a string `s` representing a **valid arithmetic expression**, implement a calculator to **evaluate it** and return the result.

* The expression string contains:

  * Non-negative integers
  * Operators `'+'`, `'-'`, `'*'`, `'/'`
  * **No parentheses**
* Division should **truncate toward zero**.
* The input string may contain **spaces**.

---

### **Example 1:**

```
Input: s = "3+2*2"
Output: 7
Explanation: 2*2 = 4, 3+4 = 7
```

### **Example 2:**

```
Input: s = " 3/2 "
Output: 1
Explanation: 3/2 = 1.5, truncate to 1
```

### **Example 3:**

```
Input: s = " 3+5 / 2 "
Output: 5
Explanation: 5/2 = 2.5, truncate to 2, 3+2 = 5
```

---

### **Constraints:**

* `1 <= s.length <= 3 * 10^5`
* `s` consists of integers, `'+'`, `'-'`, `'*'`, `'/'`, and spaces `' '`.
* The expression is **always valid**.

---

### **Follow-up / Hint:**

* Use a **stack** to handle operator precedence.
* Traverse the string and:

  1. Push numbers onto the stack.
  2. When you encounter `'*'` or `'/'`, **pop the previous number**, compute, and push the result.
  3. For `'+'` or `'-'`, push the number (with sign) onto the stack.
* At the end, **sum the stack** to get the final result.

---

If you want, I can now continue with **all remaining Expression Problems** (**Evaluate RPN, Basic Calculator I, Longest Valid Parentheses**) in the same structured format, so you have a **complete ready-to-study sheet**.

Do you want me to do that?

*/
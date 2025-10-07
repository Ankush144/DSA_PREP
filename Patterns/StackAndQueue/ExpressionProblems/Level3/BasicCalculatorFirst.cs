using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.ExpressionProblems.Level3
{
    public class BasicCalculatorFirst
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Basic Calculator I**:

---

## **Problem Name:** Basic Calculator I

### **Problem Statement:**

Given a string `s` representing a **valid arithmetic expression**, implement a calculator to **evaluate it** and return the result.

* The expression string contains:

  * Non-negative integers
  * Operators `'+'` and `'-'`
  * Parentheses `'('` and `')'`
  * Optional spaces
* The input string **does not contain `*` or `/` operators**.

---

### **Example 1:**

```
Input: s = "1 + 1"
Output: 2
```

### **Example 2:**

```
Input: s = " 2-1 + 2 "
Output: 3
```

### **Example 3:**

```
Input: s = "(1+(4+5+2)-3)+(6+8)"
Output: 23
```

---

### **Constraints:**

* `1 <= s.length <= 3 * 10^5`
* `s` consists of digits, `'+'`, `'-'`, `'('`, `')'`, and spaces `' '`.
* The expression is **always valid**.

---

### **Follow-up / Hint:**

* Use a **stack** to handle parentheses:

  1. Traverse the string character by character.
  2. Push **current result and sign** onto the stack when encountering `'('`.
  3. Pop from the stack when encountering `')'` and combine with the previous result.
* Track a **current number** and **current sign** while traversing.

---

✅ **Tip for Interviews:**

* This is the **foundation for all calculator problems**.
* Once you master Basic Calculator I, Level II and Advanced Calculator follow naturally.
* Understand how to **handle parentheses and signs using a stack** efficiently.

---

If you want, I can now **compile all Expression Problems** (Min Stack, Valid Parentheses, Basic Calculator I/II, Evaluate RPN, Longest Valid Parentheses, Advanced Calculator) into a **single ready-to-study sheet** for **interview prep**, with **level-wise difficulty and problem statements**.

Do you want me to do that?
 
*/
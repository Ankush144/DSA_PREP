using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.ExpressionProblems.Level2
{
    public class EvaluateReversePolishNotation
    {
    }
}

/*
Here’s a clear, interview-ready problem statement for **Evaluate Reverse Polish Notation (RPN):**

---

## **Problem Name:** Evaluate Reverse Polish Notation

### **Problem Statement:**

You are given an array of strings `tokens` that represents an **arithmetic expression in Reverse Polish Notation (postfix)**.

* Evaluate the expression and return the result as an integer.
* Valid operators are: `'+'`, `'-'`, `'*'`, `'/'`.
* Each operand may be an integer or another expression.
* Division should **truncate toward zero**.

---

### **Example 1:**

```
Input: tokens = ["2","1","+","3","*"]
Output: 9
Explanation: ((2 + 1) * 3) = 9
```

### **Example 2:**

```
Input: tokens = ["4","13","5","/","+"]
Output: 6
Explanation: (4 + (13 / 5)) = 6
```

### **Example 3:**

```
Input: tokens = ["10","6","9","3","+","-11","*","/","*","17","+","5","+"]
Output: 22
```

---

### **Constraints:**

* `1 <= tokens.length <= 10^4`
* `tokens[i]` is either an operator: `"+"`, `"-"`, `"*"`, `"/"` or an integer in the range `[-200, 200]`.
* The RPN expression is **always valid**.

---

### **Follow-up / Hint:**

* Use a **stack** to evaluate the expression:

  1. Traverse tokens from left to right.
  2. **Push numbers** onto the stack.
  3. When encountering an operator, **pop two numbers**, apply the operator, and **push the result** back onto the stack.
* The final number on the stack is the result.

---

If you want, I can continue with the last **Expression Problems** (**Basic Calculator I, Longest Valid Parentheses**) so you’ll have **all expression/stack problems ready for interview prep**.

Do you want me to do that?
 
*/
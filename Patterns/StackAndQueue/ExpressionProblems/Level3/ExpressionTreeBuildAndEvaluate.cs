using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.ExpressionProblems.Level3
{
    public class ExpressionTreeBuildAndEvaluate
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Expression Tree Build & Evaluate**:

---

## **Problem Name:** Expression Tree Build & Evaluate

### **Problem Statement:**

Given a **fully parenthesized arithmetic expression** as a string or a list of tokens, build an **expression tree** and evaluate it.

* The expression may contain:

  * Non-negative integers
  * Operators: `'+'`, `'-'`, `'*'`, `'/'`
  * Parentheses `'('` and `')'`
* Construct a **binary expression tree** where:

  * Leaf nodes are **operands** (numbers)
  * Internal nodes are **operators**
* Return the **evaluated integer result** of the expression.

---

### **Example 1:**

```
Input: s = "3 + 2 * 2"
Output: 7
Explanation: Build tree:
        +
       / \
      3   *
         / \
        2   2
Evaluate: 3 + (2*2) = 7
```

### **Example 2:**

```
Input: s = "(1 + (4 + 5 + 2) - 3) + (6 + 8)"
Output: 23
```

### **Example 3:**

```
Input: s = "10 / (2 + 3)"
Output: 2
```

---

### **Constraints:**

* `1 <= s.length <= 10^5`
* Division should **truncate toward zero**.
* Expression is **always valid**.

---

### **Follow-up / Hint:**

* Use a **stack-based approach**:

  1. Traverse the tokens, **push operands and operators** onto a stack.
  2. When encountering `')'`, **pop operator and operands** to build a subtree.
* Alternatively, implement a **recursive parser** to build the tree and evaluate simultaneously.
* Once the tree is built, evaluate recursively:

  * Leaf nodes return their value.
  * Internal nodes evaluate **left op right**.

---

✅ **Tip for Interviews:**

* This is a **hard expression problem** often asked as a follow-up to Basic Calculator or RPN problems.
* Shows strong understanding of **trees, recursion, and stack-based parsing**.
* Practice both **tree construction** and **evaluation** separately.

---

If you want, I can now **compile all Expression Problems** into a **single ready-to-study roadmap**, with **level-wise difficulty, problem statements, and links**, so you have a **complete sheet for interview prep**.

Do you want me to do that?
 
*/
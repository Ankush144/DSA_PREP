using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.ExpressionProblems.Level2
{
    public class LongestValidParentheses
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Longest Valid Parentheses**:

---

## **Problem Name:** Longest Valid Parentheses

### **Problem Statement:**

Given a string `s` containing only the characters `'('` and `')'`, find the **length of the longest valid (well-formed) parentheses substring**.

* A valid parentheses substring must have **matching pairs in the correct order**.

---

### **Example 1:**

```
Input: s = "(()"
Output: 2
Explanation: The longest valid substring is "()", length = 2
```

### **Example 2:**

```
Input: s = ")()())"
Output: 4
Explanation: The longest valid substring is "()()", length = 4
```

### **Example 3:**

```
Input: s = ""
Output: 0
```

---

### **Constraints:**

* `0 <= s.length <= 3 * 10^4`
* `s` consists of `'('` and `')'` characters only.

---

### **Follow-up / Hint:**

There are **three common approaches**:

1. **Stack Approach:**

   * Use a stack to store indices of `'('`.
   * Push `-1` initially to handle edge cases.
   * For each `')'`, pop the top and calculate the length with the current index.

2. **Dynamic Programming Approach:**

   * Use a DP array `dp[i]` to store the length of the longest valid substring **ending at index i**.

3. **Two-Pointer Approach:**

   * Scan left-to-right and right-to-left, counting `(` and `)`.
   * Reset counts when invalid, track the maximum length.

---

✅ **Tip for Interviews:**

* Understand **stack-based and two-pointer approaches**; both are frequently asked in interviews.
* Dry-run tricky cases like `"()(()))()"` to see how the algorithm tracks valid lengths.

---

If you want, I can now **compile all Stack & Queue problems** (Monotonic Stack, Deque, Expression Problems) **Level 1/2/3 with problem statements and links**, so you have a **complete ready-to-practice roadmap for interview prep**.

Do you want me to do that?
    
*/
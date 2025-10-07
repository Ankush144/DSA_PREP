using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level1
{
    internal class PrintAllBinaryStringsOfLengthN
    {
    }
}

/*
     Here’s a detailed **problem statement** for **Print All Binary Strings of Length N** using **Backtracking / Recursion**:

---

### **Problem: Print All Binary Strings of Length N**

**Problem Statement:**
Given an integer `n`, generate and print **all binary strings of length `n`**.

Each string should consist of only `'0'` and `'1'`.

You must solve this using **recursion and/or backtracking**.

---

### **Function Signature (C#):**

```csharp
List<string> GenerateBinaryStrings(int n);
```

---

### **Input:**

* `n` → an integer representing the length of the binary strings (1 ≤ n ≤ 20)

---

### **Output:**

* A list of all binary strings of length `n`.
* Strings can be in **any order**, but all `2^n` combinations must be present.

---

### **Example 1:**

```
Input: n = 2
Output: ["00", "01", "10", "11"]
```

### **Example 2:**

```
Input: n = 3
Output: ["000", "001", "010", "011", "100", "101", "110", "111"]
```

---

### **Hints / Approach (Backtracking):**

1. **Recursive Backtracking Template:**

   * Keep a **current string / array of characters** representing the binary string being built.
   * At each position, you have **two choices**:

     * Add `'0'`
     * Add `'1'`
   * Recurse to the next position.

2. **Base Case:**

   * When the current string reaches length `n`, add it to the result list.

3. **Backtracking Step:**

   * After recursing with `'0'` or `'1'`, remove the last character (or overwrite it) to explore the other option.

---

### **Why this is great for Backtracking:**

* Teaches **decision tree exploration**: each bit has two choices.
* Foundation for problems like **subsets, permutations with constraints, or combinatorial generation**.
* Helps understand **recursive construction of all possibilities**.

---

If you want, I can **write the full C# implementation using recursion/backtracking**, ready to run and test for any `n`.

Do you want me to do that?

*/
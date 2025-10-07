using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level1
{
    internal class GenerateAllPermutationsOfAStringOrArray
    {
    }
}

/*
 Here’s a detailed **problem statement** for **Generate All Permutations of a String or Array** using **Backtracking / Recursion**:

---

### **Problem: Generate All Permutations of a String or Array**

**Problem Statement:**
Given a string or an array of `n` distinct elements, generate **all possible permutations** of its characters or elements.

You must solve this using **recursion and/or backtracking**, without using built-in permutation functions.

---

### **Function Signature (C#):**

```csharp
List<string> GeneratePermutations(string s);
```

or for an array of integers:

```csharp
List<List<int>> GeneratePermutations(int[] arr);
```

---

### **Input:**

* `s` → a string of length `n` **OR**
* `arr` → an array of `n` distinct integers

---

### **Output:**

* A list of all **possible permutations**.
* Each permutation must have **all elements exactly once**.
* Permutations can be returned in **any order**.

---

### **Example 1 (String):**

```
Input: s = "ABC"
Output: ["ABC", "ACB", "BAC", "BCA", "CAB", "CBA"]
```

### **Example 2 (Array):**

```
Input: arr = [1,2,3]
Output: [[1,2,3],[1,3,2],[2,1,3],[2,3,1],[3,1,2],[3,2,1]]
```

---

### **Constraints:**

* 1 ≤ n ≤ 8 (larger n generates factorial(n) permutations, which grows very fast)
* All elements are distinct

---

### **Hints / Approach (Backtracking):**

1. **Recursive Backtracking Template:**

   * Start with an empty **current path** and a **visited marker** for each element.
   * At each step, **choose an unused element**, add it to the path, and recurse.
   * After recursion, **remove the element** (backtrack) to explore other choices.

2. **Base Case:**

   * If the path length equals `n`, add it to the result list.

3. **Optimization:**

   * For strings, you can convert to a `char[]` and swap elements in-place for memory efficiency.
   * For arrays, either use a `visited` array or swap elements in-place.

---

### **Why this is great for Backtracking:**

* Classic **decision-tree exploration problem**.
* Helps understand **choosing, exploring, undoing (backtracking)**.
* Forms the foundation for many **constraint-based problems** like N-Queens, Sudoku, etc.

---

If you want, I can **write the full recursive C# implementation for generating all permutations of a string and an array**, ready to run and test.

Do you want me to do that?
 
*/
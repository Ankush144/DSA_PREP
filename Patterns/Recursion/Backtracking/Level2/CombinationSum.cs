using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level2
{
    internal class CombinationSum
    {
    }
}
/*
    Here’s a detailed **problem statement** for **Combination Sum** using **Backtracking**:

---

### **Problem: Combination Sum**

**Problem Statement:**
Given an array of **distinct positive integers** `candidates` and a **target** integer `target`, find all unique combinations of `candidates` where the chosen numbers sum to `target`.

You can **use the same number from `candidates` multiple times**.

Return the list of all **unique combinations**.

---

### **Function Signature (C#):**

```csharp
List<List<int>> CombinationSum(int[] candidates, int target);
```

---

### **Input:**

* `candidates` → array of distinct positive integers
* `target` → positive integer

---

### **Output:**

* A list of lists where each inner list represents a combination of numbers from `candidates` that sum to `target`.
* Numbers in each combination should be in **non-decreasing order**.
* Combinations can be returned in **any order**.

---

### **Example 1:**

```
Input: candidates = [2,3,6,7], target = 7
Output: [[7], [2,2,3]]
Explanation: 7 can be formed by [7] or [2,2,3].
```

### **Example 2:**

```
Input: candidates = [2,3,5], target = 8
Output: [[2,2,2,2], [2,3,3], [3,5]]
```

---

### **Constraints:**

* 1 ≤ candidates.length ≤ 30
* 1 ≤ candidates[i] ≤ 200
* All elements of `candidates` are **distinct**
* 1 ≤ target ≤ 500

---

### **Hints / Approach (Backtracking):**

1. **Recursive Backtracking Template:**

   * Keep a **current path** representing the current combination.
   * Keep track of the **remaining target**.
   * For each element starting from the current index:

     * If the element ≤ remaining target, **include it** and recurse (allowing reuse).
     * After recursion, **remove it from path** (backtrack).

2. **Base Case:**

   * If remaining target == 0, add the current path to results.
   * If remaining target < 0, return (invalid path).

3. **Avoid duplicates:**

   * Always recurse from the **current index or later**, never before.

---

### **Why this is great for Backtracking:**

* Classic **choose / explore / un-choose** pattern.
* Teaches **recursive exploration with constraints**.
* Foundation for other **subset sum / combination / partitioning problems**.

---

If you want, I can **write the full C# recursive backtracking implementation for Combination Sum**, ready to run and test.

Do you want me to do that?
 
*/
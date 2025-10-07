using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level2
{
    internal class SubsetOrPowerSetGeneration
    {
    }
}
/*
 Here’s a detailed **problem statement** for **Subset / Power Set Generation** using **Backtracking**:

---

### **Problem: Subset / Power Set Generation**

**Problem Statement:**
Given an array of `n` distinct integers, generate **all possible subsets** (the power set) of the array.

You must solve this using a **backtracking approach**.

---

### **Function Signature (C#):**

```csharp
List<List<int>> GenerateSubsets(int[] nums)
```

---

### **Input:**

* `nums` → array of `n` distinct integers

---

### **Output:**

* A list of lists, where each inner list represents a subset of `nums`.
* Subsets can be returned in **any order**.

---

### **Example 1:**

```
Input: nums = [1, 2, 3]  
Output: [[], [1], [2], [3], [1,2], [1,3], [2,3], [1,2,3]]
```

### **Example 2:**

```
Input: nums = [0]  
Output: [[], [0]]
```

---

### **Constraints:**

* 1 ≤ n ≤ 16
* -10^9 ≤ nums[i] ≤ 10^9
* All elements in `nums` are distinct

---

### **Hints / Approach (Backtracking):**

1. Start with an empty **current subset**.
2. At each step, you have **two choices** for each element:

   * Include it in the current subset
   * Exclude it from the current subset
3. Recurse with the updated subset.
4. When all elements are considered, **add the current subset** to the list of results.
5. Use **backtracking** to remove the last added element when returning from recursion.

---

### **Why this is great for Backtracking:**

* Teaches **exploring all choices**, including “pick” or “not pick”.
* Forms the basis for many **subset / combination / partitioning problems**.
* Shows **how recursion + backtracking generates all possibilities efficiently**.

---

If you want, I can also **write the full C# backtracking implementation for Subset / Power Set Generation** that you can run directly.

Do you want me to do that?

 */
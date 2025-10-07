using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level3
{
    public class IPO
    {
    }
}
/*
    Sure, Ankush! Here’s the **IPO (Initial Public Offering) problem** in a clean, interview-ready format.

---

## **IPO Problem – Problem Statement**

**Problem:**

You are given **`n` projects**. Each project `i` has:

* `capital[i]` — minimum capital required to start the project
* `profits[i]` — profit earned after completing the project

You are also given:

* `W` — initial capital
* `k` — maximum number of projects you can select

Your task is to **maximize your capital** after completing **at most `k` projects**.

---

### **Input Format**

* Integer `k` — maximum number of projects
* Integer `W` — initial capital
* Array `profits[ ]` of size `n` — profits of projects
* Array `capital[ ]` of size `n` — capital required for projects

---

### **Output Format**

* Return an integer — **maximum capital achievable**

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `0 ≤ k ≤ 10^5`
* `0 ≤ W, capital[i], profits[i] ≤ 10^9`

---

### **Example 1**

```
Input:
k = 2
W = 0
profits = [1,2,3]
capital = [0,1,1]

Output: 4

Explanation:
- Initial capital W = 0
- First, select project 0 (capital 0, profit 1) → W = 1
- Now capital = 1 → can select project 1 or 2
- Select project 2 (profit 3) → W = 4
- Maximum capital after 2 projects = 4
```

---

### **Example 2**

```
Input:
k = 3
W = 0
profits = [1,2,3,4]
capital = [0,1,2,3]

Output: 7
```

---

### **Hint / Greedy + Heap Idea**

1. **Sort projects by required capital**
2. Use a **min-heap / max-heap** strategy:

   * Track all projects affordable with current capital (`W`)
   * Among affordable projects, select **project with maximum profit** → add profit to `W`
3. Repeat up to `k` times → maximize final capital

> Pattern: **Greedy + Sorting + Heap**

---

If you want, I can **also provide a ready-to-use C# skeleton for the IPO problem**, so you can practice implementing the greedy + heap approach directly.

Do you want me to do that?

 */
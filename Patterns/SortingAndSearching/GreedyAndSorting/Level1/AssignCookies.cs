using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level1
{
    public class AssignCookies
    {
    }
}

/*
    Sure, Ankush! Here’s the **Assign Cookies problem** written clearly like an interview-style problem statement.

---

## **Assign Cookies – Problem Statement**

**Problem:**

You have **`n` children** and **`m` cookies**.

* Each child `i` has a **greed factor** `g[i]`, which is the **minimum size of cookie** that will satisfy the child.
* Each cookie `j` has a **size** `s[j]`.

A child can be given **at most one cookie**, and a cookie can be given to **at most one child**.

Your task: **Assign cookies to children such that the maximum number of children are satisfied**.

Return the **maximum number of satisfied children**.

---

### **Input Format**

* Array `g[ ]` of length `n` — greed factors of children
* Array `s[ ]` of length `m` — sizes of cookies

---

### **Output Format**

* Return an integer — the **maximum number of children that can be satisfied**.

---

### **Constraints**

* `1 ≤ n, m ≤ 10^5`
* `1 ≤ g[i], s[j] ≤ 10^9`

---

### **Example 1**

```
Input:
g = [1, 2, 3]
s = [1, 1]

Output: 1

Explanation:
- Give cookie of size 1 to child with greed 1
- Only 1 child can be satisfied
```

---

### **Example 2**

```
Input:
g = [1, 2]
s = [1, 2, 3]

Output: 2

Explanation:
- Give cookie of size 1 to child with greed 1
- Give cookie of size 2 to child with greed 2
- Both children are satisfied
```

---

### **Hints / Greedy Idea**

1. **Sort `g` and `s` arrays** in ascending order.
2. Use **two pointers**: one for children, one for cookies.
3. Iterate through cookies:

   * If `cookie >= child greed` → satisfy child, move both pointers
   * Else → try next cookie
4. Count all satisfied children → **max satisfied**

---

If you want, I can **also give the C# skeleton for Assign Cookies problem** ready to implement — with the **greedy two-pointer logic**.

Do you want me to do that?

 */

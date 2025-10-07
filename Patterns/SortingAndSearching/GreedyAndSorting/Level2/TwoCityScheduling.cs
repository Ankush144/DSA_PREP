using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level2
{
    public class TwoCityScheduling
    {
    }
}
/*
 Absolutely, Ankush! Here’s the **Two City Scheduling** problem in a clean, interview-ready format.

---

## **Two City Scheduling – Problem Statement**

**Problem:**

There are **`2n` people** and **two cities, A and B**.

* The cost of flying person `i` to city A is `costs[i][0]`
* The cost of flying person `i` to city B is `costs[i][1]`

You need to **fly exactly `n` people to city A** and **n people to city B**.

Your task is to **minimize the total cost** of flying all people.

---

### **Input Format**

* Array `costs[ ][ ]` of size `2n x 2`

  * `costs[i] = [costA, costB]`

---

### **Output Format**

* Return an integer — **minimum total cost**

---

### **Constraints**

* `2 ≤ costs.length ≤ 1000` and is **even**
* `1 ≤ costs[i][j] ≤ 10^4`

---

### **Example 1**

```
Input:
costs = [[10,20],[30,200],[400,50],[30,20]]

Output: 110

Explanation:
- Send person 0 to city A → cost 10  
- Send person 1 to city A → cost 30  
- Send person 2 to city B → cost 50  
- Send person 3 to city B → cost 20  
- Total cost = 10 + 30 + 50 + 20 = 110
```

---

### **Example 2**

```
Input:
costs = [[259,770],[448,54],[926,667],[184,139],[840,118],[577,469]]

Output: 1859
```

---

### **Hint / Greedy Idea**

1. Compute **difference in cost** for each person: `diff = costA - costB`
2. **Sort people by diff** in ascending order

   * Negative diff → cheaper for city A
   * Positive diff → cheaper for city B
3. Send **first `n` people to city A**, remaining `n` to city B
4. Sum costs → minimum total cost

> Pattern: **Greedy + Sorting by cost difference**

---

If you want, I can also **create a ready-to-use C# skeleton for Two City Scheduling**, so you can practice implementing the greedy solution immediately.

Do you want me to do that?

 */
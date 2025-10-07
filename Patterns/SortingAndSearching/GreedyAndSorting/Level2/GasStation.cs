using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level2
{
    public class GasStation
    {
    }
}


/*
    Absolutely, Ankush! Here’s the **Gas Station problem** explained in a clean, interview-style format.

---

## **Gas Station – Problem Statement**

**Problem:**

There are **`n` gas stations** along a circular route.

* You are given two integer arrays:

  1. `gas[i]` — amount of gas at station `i`
  2. `cost[i]` — amount of gas required to travel from station `i` to the next station `(i+1)`

You have a **car with an unlimited tank**, but it starts empty.

Your task: **Find the starting gas station’s index** (0-based) from which you can travel **around the circuit once** without running out of gas.

* If there is no such starting point, return `-1`.
* If there are multiple valid starting points, return **any one of them**.

---

### **Input Format**

* Integer `n` — number of gas stations
* Array `gas[ ]` of length `n`
* Array `cost[ ]` of length `n`

---

### **Output Format**

* Return an integer — **index of starting gas station** or `-1` if impossible

---

### **Constraints**

* `1 ≤ n ≤ 10^5`
* `0 ≤ gas[i], cost[i] ≤ 10^4`

---

### **Example 1**

```
Input:
gas = [1, 2, 3, 4, 5]
cost = [3, 4, 5, 1, 2]

Output:
3

Explanation:
- Start at station 3 (0-based index)  
- Gas at station 3 = 4 → travel to 4 (cost 1) → remaining = 3  
- Gas at station 4 = 5 → travel to 0 (cost 2) → remaining = 6  
- Gas at station 0 = 1 → travel to 1 (cost 3) → remaining = 4  
- Gas at station 1 = 2 → travel to 2 (cost 4) → remaining = 2  
- Gas at station 2 = 3 → travel to 3 (cost 5) → remaining = 0  
- Successfully made the circuit starting from index 3
```

---

### **Example 2**

```
Input:
gas = [2, 3, 4]
cost = [3, 4, 3]

Output:
-1

Explanation:
- No starting point allows completing the circuit
```

---

### **Hint / Greedy Idea**

1. **Check total gas vs total cost:**

   * If `sum(gas) < sum(cost)` → impossible, return `-1`

2. **Single pass greedy:**

   * Keep `tank = 0` while iterating stations
   * If `tank < 0` → reset start station to `i + 1`, `tank = 0`
   * At the end, return the last valid start station

> Pattern: **Greedy + Single-pass / Circular Array**

---

If you want, I can **also give a ready-to-use C# skeleton for Gas Station**, which implements this greedy single-pass solution.

Do you want me to do that?


 */
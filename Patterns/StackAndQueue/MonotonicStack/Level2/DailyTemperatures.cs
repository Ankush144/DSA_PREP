using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.StackAndQueue.MonotonicStack.Level2
{
    internal class DailyTemperatures
    {
    }
}
/*
    Here’s a clear, interview-ready problem statement for **Daily Temperatures**:

---

## **Problem Name:** Daily Temperatures

### **Problem Statement:**

Given an array of integers `temperatures` representing the **daily temperatures**, return an array `answer` such that:

* `answer[i]` is the **number of days you have to wait** after day `i` to get a **warmer temperature**.
* If there is **no future day** with a warmer temperature, put `0` at that position.

---

### **Example 1:**

```
Input: temperatures = [73,74,75,71,69,72,76,73]
Output: [1,1,4,2,1,1,0,0]
Explanation:
- Day 0: 73 → wait 1 day to 74
- Day 1: 74 → wait 1 day to 75
- Day 2: 75 → wait 4 days to 76
- Day 3: 71 → wait 2 days to 72
- Day 4: 69 → wait 1 day to 72
- Day 5: 72 → wait 1 day to 76
- Day 6: 76 → 0 (no warmer day)
- Day 7: 73 → 0
```

### **Example 2:**

```
Input: temperatures = [30,40,50,60]
Output: [1,1,1,0]
```

---

### **Constraints:**

* `1 <= temperatures.length <= 10^5`
* `30 <= temperatures[i] <= 100`

---

### **Follow-up / Hint:**

* Solve in **O(n) time** using a **monotonic decreasing stack**:

  1. Maintain a stack of **indices of temperatures** in decreasing order.
  2. For each temperature, **pop indices** from the stack while the current temperature is higher.
  3. Calculate `answer[index] = currentIndex - index`.
  4. Push the current index onto the stack.

---

If you want, I can continue with **Trapping Rain Water, Largest Rectangle in Histogram, Sliding Window Maximum** for **Monotonic Stack**, so you’ll have a **complete monotonic stack roadmap** ready for interviews.

Do you want me to do that?

*/
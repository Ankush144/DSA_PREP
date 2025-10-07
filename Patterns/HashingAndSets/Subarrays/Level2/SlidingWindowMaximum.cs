using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Subarrays.Level2
{
    public class SlidingWindowMaximum
    {
    }
}

/*
    Here’s a complete **problem statement** for `SlidingWindowMaximum.cs`:

---

### **Problem: Sliding Window Maximum**

**Difficulty:** Medium → Hard
**Pattern:** Hashing / Arrays → Sliding Window / Deque

---

#### **Problem Statement:**

Given an integer array `nums` and an integer `k`, there is a sliding window of size `k` which moves from **left to right** across the array.

Return an array containing the **maximum value in each window**.

---

#### **Example 1:**

Input:

```csharp
int[] nums = {1,3,-1,-3,5,3,6,7};
int k = 3;
```

Output:

```
[3,3,5,5,6,7]
```

Explanation:

* Window `[1,3,-1]` → max = 3
* Window `[3,-1,-3]` → max = 3
* Window `[-1,-3,5]` → max = 5
* Window `[-3,5,3]` → max = 5
* Window `[5,3,6]` → max = 6
* Window `[3,6,7]` → max = 7

---

#### **Example 2:**

Input:

```csharp
int[] nums = {1};
int k = 1;
```

Output:

```
[1]
```

---

#### **Constraints:**

1. `1 <= nums.Length <= 10^5`
2. `-10^4 <= nums[i] <= 10^4`
3. `1 <= k <= nums.Length`

---

#### **Hints / Approach:**

* **Brute Force:** Iterate over each window → O(n*k), too slow for large `n`.
* **Optimized:** Use a **deque (double-ended queue)** to keep track of indices of useful elements:

  * Maintain elements in **decreasing order** in the deque.
  * The **front of the deque** is always the **maximum** for the current window.
* Time complexity: **O(n)**
* Space complexity: **O(k)**

---

If you want, I can also **draft a ready-to-use C# template/solution** for `SlidingWindowMaximum.cs` using a **deque**, ready for your repo.

Do you want me to do that?
 
*/
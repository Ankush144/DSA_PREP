using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Subarrays.Level3
{
    public class CountDistinctElementsInEveryWindow
    {
    }
}

/*
     Here’s a complete **problem statement** for `CountDistinctElementsInEveryWindow.cs`:

---

### **Problem: Count Distinct Elements in Every Window**

**Difficulty:** Medium → Hard
**Pattern:** Hashing → Frequency Maps / Sliding Window

---

#### **Problem Statement:**

Given an integer array `arr` of size `n` and an integer `k`, count the **number of distinct elements** in **every contiguous subarray (window) of size k**.

Return the result as an array of integers, where each element corresponds to the number of distinct elements in that window.

---

#### **Example 1:**

Input:

```csharp
int[] arr = {1, 2, 1, 3, 4, 2, 3};
int k = 4;
```

Output:

```
[3, 4, 4, 3]
```

Explanation:

* Window `[1,2,1,3]` → distinct elements = {1,2,3} → 3
* Window `[2,1,3,4]` → {1,2,3,4} → 4
* Window `[1,3,4,2]` → {1,2,3,4} → 4
* Window `[3,4,2,3]` → {2,3,4} → 3

---

#### **Example 2:**

Input:

```csharp
int[] arr = {4, 1, 1, 2, 3};
int k = 3;
```

Output:

```
[2, 3, 3]
```

---

#### **Constraints:**

1. `1 <= arr.Length <= 10^5`
2. `1 <= arr[i] <= 10^9`
3. `1 <= k <= arr.Length`

---

#### **Hints / Approach:**

* Use a **hashmap** to store the **frequency of elements** in the current window.
* Slide the window one element at a time:

  1. Add the new element to the hashmap.
  2. Remove or decrement the frequency of the element leaving the window.
  3. Count the **number of keys in the hashmap** → number of distinct elements.
* Time complexity: **O(n)**
* Space complexity: **O(k)**

---

If you want, I can also **draft a ready-to-use C# template/solution** for `CountDistinctElementsInEveryWindow.cs` using **hashmap + sliding window**, ready to paste into your repo.

Do you want me to do that?

*/
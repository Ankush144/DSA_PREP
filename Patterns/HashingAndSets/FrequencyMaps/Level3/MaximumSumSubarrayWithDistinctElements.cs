using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.FrequencyMaps.Level3
{
    public class MaximumSumSubarrayWithDistinctElements
    {
    }
}

/*
    Here’s a complete **problem statement** for `MaximumSumSubarrayWithDistinctElements.cs`:

---

### **Problem: Maximum Sum Subarray with Distinct Elements**

**Difficulty:** Medium → Hard
**Pattern:** Hashing → Frequency Maps / Sliding Window

---

#### **Problem Statement:**

Given an integer array `arr`, find the **maximum sum of a subarray** that contains **only distinct elements**.

A **subarray** is a contiguous part of the array.

---

#### **Example 1:**

Input:

```csharp
int[] arr = {4, 2, 4, 5, 6};
```

Output:

```
17
```

Explanation: The subarray `[2, 4, 5, 6]` has all distinct elements and the maximum sum = `2 + 4 + 5 + 6 = 17`.

---

#### **Example 2:**

Input:

```csharp
int[] arr = {1, 2, 3, 4, 5};
```

Output:

```
15
```

Explanation: All elements are distinct, so the maximum sum subarray is the entire array.

---

#### **Constraints:**

1. `1 <= arr.Length <= 10^5`
2. `1 <= arr[i] <= 10^9`

---

#### **Hints / Approach:**

* Use a **sliding window with a HashSet** to maintain **distinct elements**.
* Move the right pointer to expand the window; if a duplicate is found, move the left pointer until the duplicate is removed.
* Keep track of the **current window sum** and update the **maximum sum**.

---

If you want, I can also **write a ready-to-use C# template/solution** for `MaximumSumSubarrayWithDistinctElements.cs` using **sliding window + HashSet**, so it’s ready for your repo.

Do you want me to do that?
 
*/
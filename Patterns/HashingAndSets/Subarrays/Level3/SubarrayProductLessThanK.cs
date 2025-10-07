using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Subarrays.Level3
{
    public class SubarrayProductLessThanK
    {
    }
}

/*
    Here’s a complete **problem statement** for `SubarrayProductLessThanK.cs`:

---

### **Problem: Subarray Product Less Than K**

**Difficulty:** Medium → Hard
**Pattern:** Hashing / Arrays → Sliding Window / Two Pointers

---

#### **Problem Statement:**

Given an array of positive integers `nums` and an integer `k`, find the **number of contiguous subarrays** where the **product of all elements is less than k**.

---

#### **Example 1:**

Input:

```csharp
int[] nums = {10, 5, 2, 6};
int k = 100;
```

Output:

```
8
```

Explanation: The subarrays satisfying the condition are:

* `[10]`, `[5]`, `[2]`, `[6]`, `[10,5]`, `[5,2]`, `[2,6]`, `[5,2,6]`

---

#### **Example 2:**

Input:

```csharp
int[] nums = {1,2,3};
int k = 0;
```

Output:

```
0
```

Explanation: No subarray has product less than 0.

---

#### **Constraints:**

1. `1 <= nums.Length <= 10^5`
2. `1 <= nums[i] <= 1000`
3. `0 <= k <= 10^9`

---

#### **Hints / Approach:**

* Use a **sliding window with two pointers**:

  1. Maintain a `product` of elements in the current window.
  2. Expand the window to the right.
  3. If `product >= k`, shrink the window from the left until `product < k`.
  4. Count the number of subarrays ending at the current right pointer: `right - left + 1`.
* Time complexity: **O(n)**
* Space complexity: **O(1)**

---

If you want, I can also **draft a ready-to-use C# template/solution** for `SubarrayProductLessThanK.cs` using **sliding window**, ready to paste into your repo.

Do you want me to do that?
 
*/
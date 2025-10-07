using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Subarrays.Level1
{
    public class MinimumSizeSubarraySum
    {
    }
}

/*
    Here’s a complete **problem statement** for `MinimumSizeSubarraySum.cs`:

---

### **Problem: Minimum Size Subarray Sum**

**Difficulty:** Medium
**Pattern:** Hashing / Arrays → Sliding Window / Two Pointers

---

#### **Problem Statement:**

Given an array of positive integers `nums` and an integer `target`, find the **minimal length** of a **contiguous subarray** `[nums[l], nums[l+1], ..., nums[r]]` of which the sum is **greater than or equal to** `target`.

If there is **no such subarray**, return `0`.

---

#### **Example 1:**

Input:

```csharp
int target = 7;
int[] nums = {2,3,1,2,4,3};
```

Output:

```
2
```

Explanation: The subarray `[4,3]` has the minimal length under the problem constraint.

---

#### **Example 2:**

Input:

```csharp
int target = 4;
int[] nums = {1,4,4};
```

Output:

```
1
```

Explanation: The subarray `[4]` has sum ≥ 4 and minimal length = 1.

---

#### **Constraints:**

1. `1 <= nums.Length <= 10^5`
2. `1 <= nums[i] <= 10^4`
3. `1 <= target <= 10^9`

---

#### **Hints / Approach:**

* Use the **sliding window (two pointers) technique**:

  1. Start with `left = 0` and `sum = 0`.
  2. Expand the right pointer, adding `nums[right]` to `sum`.
  3. While `sum >= target`, update `minLength` and subtract `nums[left]` from `sum`, then move `left` forward.
* Time complexity: **O(n)**
* Space complexity: **O(1)**

---

If you want, I can also **write a ready-to-use C# template/solution** for `MinimumSizeSubarraySum.cs` using the sliding window approach.

Do you want me to do that?
 
*/
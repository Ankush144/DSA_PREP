using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Subarrays.Level3
{
    public class MaximumSumCircularSubarray
    {
    }
}

/*
    Here’s a complete **problem statement** for `MaximumSumCircularSubarray.cs`:

---

### **Problem: Maximum Sum Circular Subarray**

**Difficulty:** Hard
**Pattern:** Hashing / Arrays → Kadane’s Algorithm / Circular Arrays

---

#### **Problem Statement:**

Given a **circular integer array** `nums` (i.e., the next element of the last element is the first element), find the **maximum sum of a non-empty subarray**.

A **subarray** may only include each element of the array **at most once**.

---

#### **Example 1:**

Input:

```csharp
int[] nums = {1, -2, 3, -2};
```

Output:

```
3
```

Explanation: The subarray `[3]` has the maximum sum = 3.

---

#### **Example 2:**

Input:

```csharp
int[] nums = {5, -3, 5};
```

Output:

```
10
```

Explanation: The subarray `[5,5]` wraps around the circular array and has sum = 10.

---

#### **Example 3:**

Input:

```csharp
int[] nums = {-3, -2, -3};
```

Output:

```
-2
```

Explanation: The maximum sum subarray is `[-2]`.

---

#### **Constraints:**

1. `1 <= nums.Length <= 3 * 10^4`
2. `-3 * 10^4 <= nums[i] <= 3 * 10^4`

---

#### **Hints / Approach:**

* **Observation:** The maximum sum subarray is either:

  1. **Non-wrapping** → Use standard **Kadane’s Algorithm**.
  2. **Wrapping** → Maximum sum = `totalSum - minSubarraySum`

     * Find the minimum sum subarray using **Kadane’s Algorithm on inverted array**.
* Take the **maximum of the two cases**.
* Handle the edge case where all numbers are negative.

---

If you want, I can also **write a ready-to-use C# template/solution** for `MaximumSumCircularSubarray.cs` using **Kadane’s Algorithm + circular trick**, ready for your repo.

Do you want me to do that?
 
*/
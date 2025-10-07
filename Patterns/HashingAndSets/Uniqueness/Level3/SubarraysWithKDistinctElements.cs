using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Uniqueness.Level3
{
    public class SubarraysWithKDistinctElements
    {
    }
}

/*
    Here’s a complete **problem statement** for `SubarraysWithKDistinctElements.cs`:

---

### **Problem: Subarrays with K Distinct Elements**

**Difficulty:** Hard
**Pattern:** Hashing → Frequency Maps / Sliding Window

---

#### **Problem Statement:**

Given an integer array `nums` and an integer `k`, return the **number of contiguous subarrays** that contain **exactly `k` distinct integers**.

---

#### **Example 1:**

Input:

```csharp
int[] nums = {1,2,1,2,3};
int k = 2;
```

Output:

```
7
```

Explanation: The subarrays with exactly 2 distinct integers are:
`[1,2]`, `[2,1]`, `[1,2]`, `[2,3]`, `[1,2,1]`, `[2,1,2]`, `[1,2,3]`

---

#### **Example 2:**

Input:

```csharp
int[] nums = {1,2,1,3,4};
int k = 3;
```

Output:

```
3
```

Explanation: The subarrays with exactly 3 distinct integers are:
`[1,2,1,3]`, `[2,1,3]`, `[1,3,4]`

---

#### **Constraints:**

1. `1 <= nums.Length <= 10^5`
2. `1 <= nums[i] <= 10^9`
3. `1 <= k <= nums.Length`

---

#### **Hints / Approach:**

* **Observation:**

  ```
  countSubarraysWithExactlyK = countSubarraysWithAtMostK - countSubarraysWithAtMost(K-1)
  ```
* Use **sliding window + hashmap** to count subarrays with **at most K distinct elements**.
* Time complexity: **O(n)**
* Space complexity: **O(k)**

---

If you want, I can also **draft a ready-to-use C# template/solution** for `SubarraysWithKDistinctElements.cs` using **sliding window + hashmap**, ready for your repo.

Do you want me to do that?
 
*/
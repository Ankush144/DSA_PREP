using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Subarrays.Level2
{
    public class CountSubarraysWithSumK
    {
    }
}
/*
     Here’s a detailed **problem statement** for `CountSubarraysWithSumK.cs`:

---

### **Problem: Count Subarrays with Sum = K**

**Difficulty:** Medium
**Pattern:** Hashing → Frequency Maps / Prefix Sum

---

#### **Problem Statement:**

Given an integer array `nums` and an integer `k`, find the **number of continuous subarrays** whose sum equals `k`.

---

#### **Example 1:**

Input:

```csharp
int[] nums = {1, 1, 1};
int k = 2;
```

Output:

```
2
```

Explanation: The subarrays `[1,1]` (first two elements) and `[1,1]` (last two elements) both sum to `2`.

---

#### **Example 2:**

Input:

```csharp
int[] nums = {1, 2, 3};
int k = 3;
```

Output:

```
2
```

Explanation: The subarrays `[1,2]` and `[3]` sum to `3`.

---

#### **Constraints:**

1. `1 <= nums.Length <= 10^5`
2. `-10^4 <= nums[i] <= 10^4`
3. `-10^9 <= k <= 10^9`

---

#### **Hints / Approach:**

* Use a **prefix sum** array to track cumulative sums.
* Use a **hashmap** to store the frequency of prefix sums.
* For each index `i`, check if `(currentPrefixSum - k)` exists in the hashmap. If yes, increment the count by the frequency.
* Time complexity: **O(n)**
* Space complexity: **O(n)**

---

If you want, I can **write a ready-to-use C# template/solution** for `CountSubarraysWithSumK.cs` using **prefix sum + hashmap**, so it’s ready to paste in your repo.

Do you want me to do that?

*/
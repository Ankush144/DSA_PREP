using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Subarrays.Level1
{
    public class PrefixSumArray
    {
    }
}
/*
    Here’s a clear **problem statement** for `PrefixSumArray.cs`:

---

### **Problem: Prefix Sum Array**

**Difficulty:** Easy
**Pattern:** Hashing / Arrays → Prefix Sum

---

#### **Problem Statement:**

Given an integer array `arr` of size `n`, compute the **prefix sum array** `prefixSum` where:

```
prefixSum[i] = arr[0] + arr[1] + ... + arr[i]
```

for all `0 <= i < n`.

The prefix sum array allows you to quickly compute the sum of any subarray `[l, r]` using:

```
sum(l, r) = prefixSum[r] - (l > 0 ? prefixSum[l-1] : 0)
```

---

#### **Example 1:**

Input:

```csharp
int[] arr = {1, 2, 3, 4, 5};
```

Output:

```
[1, 3, 6, 10, 15]
```

Explanation:

* prefixSum[0] = 1
* prefixSum[1] = 1 + 2 = 3
* prefixSum[2] = 1 + 2 + 3 = 6
* prefixSum[3] = 10
* prefixSum[4] = 15

---

#### **Example 2:**

Input:

```csharp
int[] arr = {4, -2, 7, 1};
```

Output:

```
[4, 2, 9, 10]
```

---

#### **Constraints:**

1. `1 <= arr.Length <= 10^5`
2. `-10^9 <= arr[i] <= 10^9`

---

#### **Follow-up / Variations:**

* Compute **2D prefix sum array** for matrices.
* Use prefix sums to answer **range sum queries efficiently**.
* Use **modular prefix sums** for subarray sum problems with modulo.

---

If you want, I can also **draft a C# template/solution** for `PrefixSumArray.cs` ready to paste into your repo.

Do you want me to do that?

*/
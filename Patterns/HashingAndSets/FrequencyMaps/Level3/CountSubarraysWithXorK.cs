using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.FrequencyMaps.Level3
{
    public class CountSubarraysWithXorK
    {
    }
}
/*
    Here’s a complete **problem statement** for `CountSubarraysWithXorK.cs`:

---

### **Problem: Count Subarrays with XOR = K**

**Difficulty:** Hard
**Pattern:** Hashing → Frequency Maps / Bit Manipulation

---

#### **Problem Statement:**

Given an integer array `arr` and an integer `k`, find the **number of subarrays** whose XOR of all elements is equal to `k`.

A **subarray** is a contiguous part of the array.

---

#### **Example 1:**

Input:

```csharp
int[] arr = {4, 2, 2, 6, 4};
int k = 6;
```

Output:

```
4
```

Explanation: The subarrays with XOR = 6 are:

* `[4, 2] → 4 ^ 2 = 6`
* `[2, 2, 6] → 2 ^ 2 ^ 6 = 6`
* `[6] → 6`
* `[2, 6, 4] → 2 ^ 6 ^ 4 = 6`

---

#### **Example 2:**

Input:

```csharp
int[] arr = {5, 6, 7, 8, 9};
int k = 5;
```

Output:

```
2
```

Explanation: Subarrays `[5]` and `[5,6,7,8,9]` (if XOR = 5)

---

#### **Constraints:**

1. `1 <= arr.Length <= 10^5`
2. `0 <= arr[i] <= 10^9`
3. `0 <= k <= 10^9`

---

#### **Hints / Approach:**

* Use **prefix XOR**:

  * Let `prefixXor[i]` be XOR of elements from `0` to `i`.
  * For a subarray `[l, r]`, XOR = `prefixXor[r] ^ prefixXor[l-1]`.
* Use a **hashmap** to count the frequency of prefix XORs.
* For each element, check if `(prefixXor ^ k)` exists in the hashmap to count valid subarrays.

---

If you want, I can **write a ready-to-use C# template/solution** for `CountSubarraysWithXorK.cs` using **prefix XOR + hashmap**, so it’s ready to paste in your repo.

Do you want me to do that?
 
*/
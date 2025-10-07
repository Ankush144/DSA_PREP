using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.DynamicProgramming.Bitmask.Level1
{
    internal class CountSubsetsWithPropertiesBasic
    {
    }
}
/*
Here’s a concrete **problem statement** you can put in your `CountSubsetsWithPropertiesBasic` class for **Level 1 Bitmask DP**:

---

## **Problem Name:** Count Subsets With Sum Divisible by K

### **Problem Statement:**

Given an array of integers `nums` and an integer `K`, count the number of **subsets** of `nums` whose sum is **divisible by `K`**.

* A **subset** can be empty or contain any number of elements from `nums`.
* Return the **total count** of valid subsets.

---

### **Example 1:**

```
Input: nums = [1, 2, 3], K = 3
Output: 4
Explanation:
Subsets divisible by 3:
- [] → sum = 0
- [3] → sum = 3
- [1,2] → sum = 3
- [1,2,3] → sum = 6
```

### **Example 2:**

```
Input: nums = [2, 4, 6], K = 2
Output: 8
Explanation:
All subsets have sum divisible by 2
```

---

### **Constraints:**

* `1 <= nums.length <= 16`  → small N, so bitmask can represent subsets
* `-10^3 <= nums[i] <= 10^3`
* `1 <= K <= 1000`

---

### **Hint / Approach:**

* Use **bitmasking** to iterate through all subsets:

  ```csharp
  for (int mask = 0; mask < (1 << nums.Length); mask++) { ... }
  ```

* For each `mask`, calculate the **sum of selected elements**.

* Increment count if `sum % K == 0`.

* This is **Level 1 Bitmask DP / subset problem**, ideal for learning how bitmask encodes subsets.

---

If you want, I can also **write the C# code skeleton for this inside your class**, so you can **start practicing immediately**.

Do you want me to do that?
 
*/
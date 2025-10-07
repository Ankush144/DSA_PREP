using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Uniqueness.Level2
{
    public class RemoveDuplicatesFromArray
    {
    }
}

/*
    Here’s a complete **problem statement** for `RemoveDuplicatesFromArray.cs`:

---

### **Problem: Remove Duplicates from an Array**

**Difficulty:** Easy → Medium
**Pattern:** Hashing → Sets / Arrays

---

#### **Problem Statement:**

Given an integer array `nums`, **remove all duplicate elements** such that each element appears **only once**.

Return a **new array** containing the unique elements, or modify the array **in-place** if required.

The order of elements **does not matter**.

---

#### **Example 1:**

Input:

```csharp
int[] nums = {1, 1, 2};
```

Output:

```
[1, 2]
```

Explanation: The duplicates `1` are removed.

---

#### **Example 2:**

Input:

```csharp
int[] nums = {0,0,1,1,1,2,2,3,3,4};
```

Output:

```
[0,1,2,3,4]
```

Explanation: All duplicates are removed, leaving only unique elements.

---

#### **Constraints:**

1. `0 <= nums.Length <= 10^5`
2. `-10^9 <= nums[i] <= 10^9`

---

#### **Hints / Approach:**

* **Using HashSet:**

  * Add each element to a HashSet to automatically remove duplicates.
  * Time complexity: **O(n)**, Space complexity: **O(n)**.

* **In-place (if array is sorted):**

  * Use **two pointers**: one for reading, one for writing unique elements.
  * Time complexity: **O(n)**, Space complexity: **O(1)**.

---

If you want, I can also **draft a ready-to-use C# template/solution** for `RemoveDuplicatesFromArray.cs` using a **HashSet or in-place approach**, ready for your repo.

Do you want me to do that?

*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Uniqueness.Level2
{
    public class LongestConsecutiveSequence
    {
    }
}

/*
    Here’s a complete **problem statement** for `LongestConsecutiveSequence.cs`:

---

### **Problem: Longest Consecutive Sequence**

**Difficulty:** Medium → Hard
**Pattern:** Hashing → Sets / Frequency Maps

---

#### **Problem Statement:**

Given an unsorted integer array `nums`, find the length of the **longest consecutive elements sequence**.

You must write an algorithm that runs in **O(n) time**.

---

#### **Example 1:**

Input:

```csharp
int[] nums = {100, 4, 200, 1, 3, 2};
```

Output:

```
4
```

Explanation: The longest consecutive sequence is `[1, 2, 3, 4]`. Its length is 4.

---

#### **Example 2:**

Input:

```csharp
int[] nums = {0, 3, 7, 2, 5, 8, 4, 6, 0, 1};
```

Output:

```
9
```

Explanation: The longest consecutive sequence is `[0, 1, 2, 3, 4, 5, 6, 7, 8]`. Its length is 9.

---

#### **Constraints:**

1. `0 <= nums.Length <= 10^5`
2. `-10^9 <= nums[i] <= 10^9`

---

#### **Hints / Approach:**

* Use a **HashSet** to store all elements.
* For each element `num`, check if `num-1` is **not in the set** (start of a sequence).
* If yes, count consecutive numbers starting from `num` until the sequence ends.
* Keep track of the **maximum sequence length**.
* Time complexity: **O(n)**
* Space complexity: **O(n)**

---

If you want, I can also **draft a ready-to-use C# template/solution** for `LongestConsecutiveSequence.cs` using a **HashSet**, ready for your repo.

Do you want me to do that?

*/
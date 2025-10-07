using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Subarrays.Level2
{
    public class LongestSubarrayWithOnesAfterReplacement
    {
    }
}
/*
    Here’s a complete **problem statement** for `LongestSubarrayWithOnesAfterReplacement.cs`:

---

### **Problem: Longest Subarray with Ones After Replacement**

**Difficulty:** Medium → Hard
**Pattern:** Hashing / Arrays → Sliding Window / Two Pointers

---

#### **Problem Statement:**

Given a binary array `nums` (consisting of only `0`s and `1`s) and an integer `k`, you can **flip at most `k` zeros** to `1`s.

Find the **length of the longest contiguous subarray** containing only `1`s after performing at most `k` flips.

---

#### **Example 1:**

Input:

```csharp
int[] nums = {1, 0, 0, 1, 1, 0, 1};
int k = 2;
```

Output:

```
6
```

Explanation:

* Flip two zeros: `[0,0]` → `[1,1]`.
* The array becomes `[1,1,1,1,1,1,1]`.
* Longest contiguous 1s = 6.

---

#### **Example 2:**

Input:

```csharp
int[] nums = {0, 0, 1, 1, 0, 1, 0, 1, 1, 1};
int k = 3;
```

Output:

```
9
```

Explanation:

* Flip three zeros optimally.
* The longest contiguous 1s subarray has length 9.

---

#### **Constraints:**

1. `1 <= nums.Length <= 10^5`
2. `nums[i]` is `0` or `1`.
3. `0 <= k <= nums.Length`

---

#### **Hints / Approach:**

* Use the **sliding window technique**:

  1. Maintain a window `[left, right]`.
  2. Count the number of zeros in the current window.
  3. If zeros exceed `k`, shrink the window from the left.
* Keep track of the **maximum window size** during iteration.
* Time complexity: **O(n)**
* Space complexity: **O(1)**

---

If you want, I can also **draft a ready-to-use C# template/solution** for `LongestSubarrayWithOnesAfterReplacement.cs` using **sliding window**, ready for your repo.

Do you want me to do that?
 
*/
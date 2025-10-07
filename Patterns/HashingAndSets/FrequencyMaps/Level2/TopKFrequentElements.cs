using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.FrequencyMaps.Level2
{
    public class TopKFrequentElements
    {
    }
}
/*
    Here’s a detailed **problem statement** for `TopKFrequentElements.cs`:

---

### **Problem: Top K Frequent Elements**

**Difficulty:** Medium
**Pattern:** Hashing → Frequency Maps / Heap

---

#### **Problem Statement:**

Given an integer array `nums` and an integer `k`, return the **k most frequent elements** in the array.

You may return the answer in **any order**.

---

#### **Example 1:**

Input:

```csharp
int[] nums = {1, 1, 1, 2, 2, 3};
int k = 2;
```

Output:

```
[1, 2]
```

Explanation: `1` appears 3 times, `2` appears 2 times, and `3` appears 1 time. The top 2 frequent elements are `[1,2]`.

---

#### **Example 2:**

Input:

```csharp
int[] nums = {1};
int k = 1;
```

Output:

```
[1]
```

Explanation: The only element is `1`.

---

#### **Constraints:**

1. `1 <= nums.Length <= 10^5`
2. `k` is in the range `[1, number of unique elements in nums]`
3. It is guaranteed that the answer is **unique**.

---

#### **Hints / Approach:**

* Use a **hashmap** to count the frequency of each element.
* Use a **min-heap (priority queue)** or **bucket sort** to find the top `k` frequent elements efficiently.
* Time complexity goal: **O(n log k) or O(n)**.

---

If you want, I can also **write a C# template/solution** for `TopKFrequentElements.cs` using **hashmap + heap**, ready to use in your repo.

Do you want me to do that?
 
*/
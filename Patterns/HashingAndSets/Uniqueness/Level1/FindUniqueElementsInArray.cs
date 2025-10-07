using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.HashingAndSets.Uniqueness.Level1
{
    public class FindUniqueElementsInArray
    {
    }
}

/*
    Here’s a complete **problem statement** for `FindUniqueElementsInArray.cs`:

---

### **Problem: Find Unique Elements in an Array**

**Difficulty:** Easy → Medium
**Pattern:** Hashing → Sets / Frequency Maps

---

#### **Problem Statement:**

Given an integer array `arr`, find all elements that appear **exactly once** in the array.

Return the unique elements in **any order**.

---

#### **Example 1:**

Input:

```csharp
int[] arr = {1, 2, 2, 3, 4, 4, 5};
```

Output:

```
[1, 3, 5]
```

Explanation: Only `1`, `3`, and `5` appear **exactly once** in the array.

---

#### **Example 2:**

Input:

```csharp
int[] arr = {1, 1, 1, 2, 2};
```

Output:

```
[]
```

Explanation: No element appears exactly once.

---

#### **Constraints:**

1. `1 <= arr.Length <= 10^5`
2. `-10^9 <= arr[i] <= 10^9`

---

#### **Hints / Approach:**

* Use a **hashmap** to store the **frequency** of each element.
* Iterate over the hashmap and collect elements with **frequency = 1**.
* Time complexity: **O(n)**
* Space complexity: **O(n)**

---

If you want, I can also **draft a ready-to-use C# template/solution** for `FindUniqueElementsInArray.cs` using a **hashmap**, ready for your repo.

Do you want me to do that?

*/
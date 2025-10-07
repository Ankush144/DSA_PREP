using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.BinarySearch.Level3
{
    public class MaximumDistanceToClosestPerson
    {
    }
}
/*Here’s a **binary search–oriented problem statement** for **Maximum Distance to Closest Person**:

---

### **Problem Statement: Maximum Distance to Closest Person (Binary Search Approach)**

**Description:**
You are given a **row of seats** represented by an array `seats` of size `n` where:

* `seats[i] = 1` indicates the seat is **occupied**.
* `seats[i] = 0` indicates the seat is **empty**.

You want to find an empty seat to sit in such that the **distance to the closest occupied seat is maximized**.

* Your solution should aim to use **binary search on positions or distances** to efficiently find the maximum distance.

**Function Signature:**

```csharp
int MaxDistToClosest(int[] seats)
```

**Input:**

* `seats`: An integer array of size `n` (`2 <= n <= 10^5`) containing only 0s and 1s.

**Output:**

* An integer representing the **maximum distance to the closest occupied seat** if you sit optimally.

**Example 1:**

```
Input: seats = [1,0,0,0,1,0,1]
Output: 2
Explanation: 
Sitting at index 2 or 3 maximizes distance to closest person (2 seats away from nearest occupied seat).
```

**Example 2:**

```
Input: seats = [1,0,0,0]
Output: 3
Explanation: 
Sitting at the last seat (index 3) gives distance 3 to the nearest occupied seat at index 0.
```

**Constraints:**

* `2 <= n <= 10^5`
* `seats[i]` is `0` or `1`.
* There is at least one empty seat and one occupied seat.

**Hint / Note:**

* You can use **binary search on empty positions** to determine the largest minimum distance to a 1.
* Alternatively, compute distances between consecutive occupied seats and check edge cases at the start and end.
* Aim for **O(log n)** using binary search for large `n`.

---

If you want, I can also provide a **C# binary search solution** for this problem that handles large arrays efficiently.

Do you want me to do that?
*/
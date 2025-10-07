using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.BinarySearch.Level3
{
    public class BookAllocationProblem
    {
    }
}
/*Here’s a detailed problem statement for the **Book Allocation Problem** using binary search:

---

### **Problem Statement: Book Allocation Problem**

**Description:**
You are given `n` books, where the `i`-th book has `pages[i]` pages. There are `m` students, and the books need to be allocated to the students **consecutively**.

Your task is to allocate books to students such that:

1. Each student gets at least one book.
2. Books are allocated **in order** (consecutive books).
3. The **maximum number of pages assigned to a student is minimized**.

Write a program to find the **minimum possible value of the maximum pages assigned to a student** using **binary search**.

**Function Signature:**

```csharp
int AllocateBooks(int[] pages, int m)
```

**Input:**

* `pages`: An integer array of size `n` where `pages[i]` represents the number of pages in the `i`-th book (`1 <= pages[i] <= 10^9`).
* `m`: The number of students (`1 <= m <= n`).

**Output:**

* An integer representing the **minimum possible maximum number of pages** allocated to a student.

**Example 1:**

```
Input: pages = [12, 34, 67, 90], m = 2
Output: 113
Explanation:
Allocate books as [12, 34, 67] to student 1 and [90] to student 2. Maximum pages = 113.
```

**Example 2:**

```
Input: pages = [10, 20, 30, 40], m = 2
Output: 60
Explanation:
Allocate books as [10, 20, 30] to student 1 and [40] to student 2. Maximum pages = 60.
```

**Constraints:**

* `1 <= n <= 10^5`
* `1 <= m <= n`
* `1 <= pages[i] <= 10^9`

**Hint / Note:**

* Use **binary search on the answer** (the maximum pages per student).
* For a candidate maximum `maxPages`, check if it is possible to allocate books to all students without exceeding `maxPages`.
* The answer lies in the range `[max(pages), sum(pages)]`.

---

I can also provide a **C# binary search solution with detailed explanation** for this problem if you want.

Do you want me to do that?
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.SortingAndSearching.GreedyAndSorting.Level2
{
    public class MeetingRoomsFirstAndSecond
    {
    }
}


/*
 Absolutely, Ankush! Let’s write **Meeting Rooms I & II** in a clean interview-style problem statement.

---

## **Meeting Rooms I & II – Problem Statement**

There are **n meetings** to be scheduled in a meeting room (or multiple rooms). Each meeting has a **start time** and an **end time**.

We have two variations:

---

### **Meeting Rooms I (LeetCode 252)**

**Problem:**

Determine if a person could attend **all meetings** without any overlaps.

* Input: Array of meetings where `meeting[i] = [start, end]`
* Output: `true` if a person can attend all meetings without conflict, else `false`

**Constraints:**

* `1 ≤ n ≤ 10^5`
* `0 ≤ start[i] < end[i] ≤ 10^9`

**Example 1:**

```
Input: [[0,30],[5,10],[15,20]]
Output: false
Explanation: Meetings [0,30] and [5,10] overlap
```

**Example 2:**

```
Input: [[7,10],[2,4]]
Output: true
Explanation: No overlapping meetings
```

**Hint / Idea:**

* Sort meetings by start time
* Iterate and check if `current.start < previous.end` → overlap exists

---

### **Meeting Rooms II (LeetCode 253)**

**Problem:**

Given an array of meetings `meeting[i] = [start, end]`, find the **minimum number of meeting rooms** required so that all meetings can take place.

**Constraints:**

* `1 ≤ n ≤ 10^5`
* `0 ≤ start[i] < end[i] ≤ 10^9`

**Example 1:**

```
Input: [[0,30],[5,10],[15,20]]
Output: 2
Explanation: 
- Meeting 1: 0-30
- Meeting 2: 5-10 → needs separate room  
- Meeting 3: 15-20 → can use room of meeting 2 (finished at 10)  
- Minimum rooms = 2
```

**Example 2:**

```
Input: [[7,10],[2,4]]
Output: 1
Explanation: Meetings do not overlap → only 1 room needed
```

**Hint / Idea:**

1. **Sort start and end times separately**
2. Use **two pointers** (or min-heap):

   * Pointer `i` for start times
   * Pointer `j` for end times
   * Count concurrent meetings → track maximum count → minimum rooms needed

> Pattern: **Sort + Sweep line / Greedy**

---

If you want, I can **also create a ready-to-use C# skeleton** for both **Meeting Rooms I & II** so you can practice implementing these two patterns directly.

Do you want me to do that?

 */
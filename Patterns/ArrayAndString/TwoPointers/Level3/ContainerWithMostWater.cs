using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.TwoPointers.Level3
{
    public class ContainerWithMostWater
    {
        public ContainerWithMostWater(int[] bars)
        {
            int first = 0;
            int last = bars.Length-1;
            int maxarea = 0;
            int barnumber1 = 0;
            int barnumber2 = 0;
            while (first<last)
            {
                var height = Math.Min(bars[first],bars[last]);
                var width = Math.Abs(last-first);
                var area = height * width;
                if (maxarea < area)
                {
                    maxarea = area;
                    barnumber1 = first;
                    barnumber2 = last;
                }
                //we need a larger area , so increase the lower bar
                if (bars[first] > bars[last])
                {
                    last--;
                }
                else
                {
                    first++;
                }
            }
            Console.WriteLine
                (
                    $"The area is {maxarea}. The bars are {bars[barnumber1]} at position {barnumber1} and  {bars[barnumber2]} at position {barnumber2}"
                );
        }
    }
}
/*Here’s the **problem statement** for **Container With Most Water** (a very popular two-pointers problem):

---

### 🌊 Problem: Container With Most Water

You are given an integer array `height` of length `n`.
There are `n` vertical lines drawn such that the two endpoints of the `i`-th line are `(i, 0)` and `(i, height[i])`.

Find **two lines** that together with the x-axis form a container, such that the container contains the **most water**.

Return the **maximum amount of water** a container can store.

---

### 🔎 Example 1

**Input:**

```
height = [1, 8, 6, 2, 5, 4, 8, 3, 7]
```

**Output:**

```
49
```

**Explanation:**
The vertical lines at indices `1` and `8` form a container.

* Width = 8 - 1 = 7
* Height = min(8, 7) = 7
* Area = 7 \* 7 = 49

---

### 🔎 Example 2

**Input:**

```
height = [1, 1]
```

**Output:**

```
1
```

---

### ⚡ Constraints

* `n >= 2`
* `1 <= height[i] <= 10⁴`

---

👉 Would you like me to also break this problem down into **approaches (brute force vs. two pointers)** like we did for the earlier ones, so you can add it into your notes?

 simple langugage :
                        the array is give, this array is representing height of  lines, they are suppose to stand vertically near each other at a distance of (j-i)
                        where i and j are the index of values respectivaly.
                        so what is the combination of two lines that will store the maximum water in between them, so find the maxarea inshort.


                        start = 0
                        end = arr.Length-1
                        area = (end-start) * min(arr[start],arr[end])
                        maxarea = max(maxarea,area);
                        to increase the area , what can we do ?
                                check which vertical line is smaller, if left one is smaller do start++ else do end--
 */



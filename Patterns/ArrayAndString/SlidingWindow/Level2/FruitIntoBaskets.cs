using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level2
{
    //Longest Subarray with At Most 2 Different Numbers
    public class FruitIntoBaskets
    {
        public FruitIntoBaskets(int[] fruits)
        {
            int k = 2;
            int maxwindowsize = -1;
            int start = 0;
            int end = 0;
            int minstart = 0;
            int minend = fruits.Length-1;
            Dictionary<int,int> map = new Dictionary<int,int>();
            while (end < fruits.Length)
            {
                //setting the map
                if (map.ContainsKey(fruits[end]))
                {
                    map[fruits[end]]++;
                }
                else
                {
                    map.Add(fruits[end], 1);
                }
                while (map.Count>2 && start<fruits.Length) 
                {
                    map[fruits[start]]--;
                    if (map[fruits[start]] == 0)
                        map.Remove(fruits[start]);
                    start++;
                }
                var windowsize = end - start + 1;
                if (maxwindowsize < windowsize)
                {
                    maxwindowsize = windowsize;
                    minstart = start;
                    minend = end;
                }
                end++;
            }
            for (int i= minstart; i<=minend;i++)
            {
                Console.Write(fruits[i]+" ");
            }
        }
    }
}
/*Perfect 👍 The **Fruit Into Baskets** problem is also a **classic sliding window** problem (LeetCode #904).
Here’s the **problem statement**:

---

### 📝 Problem Statement: **Fruit Into Baskets**

You are visiting a row of fruit trees, where each tree produces exactly one type of fruit.
You are given an integer array `fruits`, where `fruits[i]` is the **type of fruit** the `i-th` tree produces.

You have **two baskets**, and each basket can only hold **one type of fruit**.
You want to pick as many fruits as possible, subject to the following rules:

1. You must pick **exactly one fruit from every tree you visit** (starting from any tree, moving to the right).
2. Once you encounter a third fruit type, you must stop (since you only have 2 baskets).

Return the **maximum number of fruits** you can collect in total.

---

### 🔹 Example 1:

**Input:**

```
fruits = [1,2,1]
```

**Output:**

```
3
```

**Explanation:**
We can pick all fruits since there are only 2 types (1 and 2).

---

### 🔹 Example 2:

**Input:**

```
fruits = [0,1,2,2]
```

**Output:**

```
3
```

**Explanation:**
Pick `[1,2,2]`. Once we include `0,1,2` we exceed 2 fruit types, so max = 3.

---

### 🔹 Example 3:

**Input:**

```
fruits = [1,2,3,2,2]
```

**Output:**

```
4
```

**Explanation:**
We can pick `[2,3,2,2]`.

---

### 🔹 Constraints:

* `1 <= fruits.length <= 10^5`
* `0 <= fruits[i] < fruits.length`

---

👉 This is essentially the **Longest Substring With At Most 2 Distinct Characters** problem, just disguised as fruits 🍎🍊.

Would you like me to also **map this to your existing sliding window template** (like the `LongestSubstringWithAtMostKDistinctCharacters`) so you can implement it directly?
Perfect 👍 The **Fruit Into Baskets** problem is also a **classic sliding window** problem (LeetCode #904).
Here’s the **problem statement**:

---

### 📝 Problem Statement: **Fruit Into Baskets**

You are visiting a row of fruit trees, where each tree produces exactly one type of fruit.
You are given an integer array `fruits`, where `fruits[i]` is the **type of fruit** the `i-th` tree produces.

You have **two baskets**, and each basket can only hold **one type of fruit**.
You want to pick as many fruits as possible, subject to the following rules:

1. You must pick **exactly one fruit from every tree you visit** (starting from any tree, moving to the right).
2. Once you encounter a third fruit type, you must stop (since you only have 2 baskets).

Return the **maximum number of fruits** you can collect in total.

---

### 🔹 Example 1:

**Input:**

```
fruits = [1,2,1]
```

**Output:**

```
3
```

**Explanation:**
We can pick all fruits since there are only 2 types (1 and 2).

---

### 🔹 Example 2:

**Input:**

```
fruits = [0,1,2,2]
```

**Output:**

```
3
```

**Explanation:**
Pick `[1,2,2]`. Once we include `0,1,2` we exceed 2 fruit types, so max = 3.

---

### 🔹 Example 3:

**Input:**

```
fruits = [1,2,3,2,2]
```

**Output:**

```
4
```

**Explanation:**
We can pick `[2,3,2,2]`.

---

### 🔹 Constraints:

* `1 <= fruits.length <= 10^5`
* `0 <= fruits[i] < fruits.length`

---

👉 This is essentially the **Longest Substring With At Most 2 Distinct Characters** problem, just disguised as fruits 🍎🍊.

Would you like me to also **map this to your existing sliding window template** (like the `LongestSubstringWithAtMostKDistinctCharacters`) so you can implement it directly?
*/
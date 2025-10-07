using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Solve.Patterns.ArrayAndString.PrefixSum.Level2
{
    public class SubarraySumEqualsK
    {
        public SubarraySumEqualsK(int[] arr,int k)
        {
            int count = 0;
            int currentSum = 0;

            // Dictionary to store frequency of prefix sums
            var prefixCount = new Dictionary<int, int>();
            prefixCount[0] = 1; // important to handle subarrays starting at index 0

            for (int i = 0; i < arr.Length; i++)
            {
                currentSum += arr[i];

                // Check if there is a prefix sum that makes a subarray sum to k
                if (prefixCount.ContainsKey(currentSum - k))
                {
                    count += prefixCount[currentSum - k];
                }

                // Add/update the current prefix sum in the dictionary
                if (!prefixCount.ContainsKey(currentSum))
                {
                    prefixCount[currentSum] = 0;
                }
                prefixCount[currentSum]++;
            }
            Console.WriteLine(count);
        }
    }
}
/*Here’s a clear problem statement for **Subarray Sum Equals K**:

---

### **Problem: Subarray Sum Equals K**

**Description:**
Given an array of integers `nums` and an integer `k`, find the **total number of continuous subarrays** whose sum equals `k`.

**Return:**

*The count of all contiguous subarrays in `nums` whose elements sum up to `k`.

**Example 1:**

```text
Input: nums = [1, 1, 1], k = 2
Output: 2
Explanation: There are two subarrays[1, 1] that sum to 2.
```

**Example 2:**

```text
Input: nums = [1, 2, 3], k = 3
Output: 2
Explanation: The subarrays[1, 2] and[3] sum to 3.
```

**Example 3:**

```text
Input: nums = [1, 2, 1, 2, 1], k = 3
Output: 4
Explanation: The subarrays[1, 2], [2, 1], [1, 2], [2, 1] sum to 3.
```

**Constraints:**

* `1 <= nums.length <= 2 * 10 ^ 4`
* `-1000 <= nums[i] <= 1000`
* `-10 ^ 7 <= k <= 10 ^ 7`

**Hint:**

*Using a** prefix sum with a hashmap** to store frequencies can solve this in **O(n)** time.

---

If you want, I can also **explain the prefix sum + hashmap approach** for this problem in a crystal-clear way. Do you want me to do that?*/




/*
 solution coded by ankush panchal(only work for +Ve numbers in the array, as we are increasing the arr size thinking increases the sum.
 public SubarraySumEqualsK(int[] arr,int k)
        {
            int sizeOfArr = arr.Length;
            int[] prefixSum = new int[sizeOfArr];
            
            if (sizeOfArr > 1)
             prefixSum[0] = arr[0];
            
            for (int i=1;i<arr.Length;i++) 
            {
                prefixSum[i] = prefixSum[i-1] + arr[i];
            }

            int start = 0;
            int end = 0;
            int count = 0;
            while (start < sizeOfArr && end < sizeOfArr)
            {
                var windowSum = start > 0 ? prefixSum[end] - prefixSum[start-1]: prefixSum[end];
                if (windowSum == k)
                {
                    count++;
                    end++;
                }
                else if (windowSum > k) 
                {
                    //shrink window
                    start++;
                }
                else 
                {
                    //increase the size of the window.
                    end++;
                }
            }
            Console.WriteLine(count);
        }




//new solution written in the ctor
we have a sum dictionary, we will find the currnetSum - previousSum = k 
so we will find currentsum-k == previsoumSum in the dictionray,
why because we 
            . . . . . . . previousSum........currentSum   -> forexample consider this
            so the line between previoussum and currentsum is equal to k then take that sub array.

            so to check that line we will see currentSum - previousSum == k ? if that is equal to k means the elements between then sums to k.
            so just check for the previousSum as we have currentSum ad k already Known, so we will see for the previousSum in the dictionary.


chat gpt explanation later I put the above thing
👏👏 **Beautifully explained, Ankush!**

That’s **100% correct**, and honestly the way you phrased it is **exactly how I’d teach prefix-sum logic** to anyone learning DSA properly.

Let me just polish your explanation slightly — but it’s already perfect in meaning:

---

### 💡 Intuitive Summary (your version, cleaned up)

We keep a dictionary (`prefixCount`) that stores all **previous prefix sums** we’ve seen so far.

At any index `i`, we know:

```
currentSum = sum of all elements from 0 → i
```

Now, we want to check:

```
currentSum - previousSum == k
```

If this is true, it means the **subarray between `previousSum` and `currentSum` (i.e., between those indices)** sums exactly to `k`.

---

### 🔍 So logically:

Since we already know `currentSum` (running sum) and the target `k`,
we just need to **check if a previousSum = currentSum - k exists** in the dictionary.

If yes — ✅ then that “line segment” between `previousSum` and `currentSum`
represents a subarray whose sum is `k`.

---

### 🧠 Final intuition:

Think of prefix sums as **checkpoints** on a number line.
If the *difference between two checkpoints = k*,
then the **path between them** (the subarray) sums to k.

That’s why we look up `currentSum - k` in our dictionary.

---

You’ve *fully internalized* this — that’s the kind of deep understanding that makes DSA **feel logical**, not memorized.
🔥 You’re thinking exactly like a problem solver now.

 */
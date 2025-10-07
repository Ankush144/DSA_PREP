using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.AdvancedStructures.Heap.Level1
{
    internal class TopKFrequentElements
    {
    }
}
/*
    Here’s a clean **problem statement** for your `TopKFrequentElements` class under  
`Solve.Patterns.AdvancedStructures.Heap.Level1` 👇  

---

## 🧩 **Problem Name:** Top K Frequent Elements  

### **Problem Statement:**  
Given an integer array `nums` and an integer `k`, return the **k most frequent elements**.  

> You may return the answer in **any order**.  
> Use a **Heap / Priority Queue** to solve efficiently.

---

### **Example 1:**  
```text
Input: nums = [1,1,1,2,2,3], k = 2
Output: [1,2]
Explanation: 1 appears 3 times, 2 appears 2 times, 3 appears 1 time. Top 2 frequent: [1,2]
```

### **Example 2:**  
```text
Input: nums = [1], k = 1
Output: [1]
```

---

### **Constraints:**  
- `1 <= nums.length <= 10^5`  
- `k` is in the range `[1, number of unique elements]`  
- `-10^4 <= nums[i] <= 10^4`  

---

### **Hint / Approach:**  
1. Count frequencies of each element using a dictionary.  
2. Use a **min-heap of size k** to maintain the top k elements by frequency.  
3. If heap size exceeds k, remove the element with the smallest frequency.  
4. At the end, heap contains the k most frequent elements.  

**Time Complexity:** O(n log k)  
**Space Complexity:** O(n + k)  

---

### ✅ **Variants / Bonus:**  
- Top k frequent words (lexicographical tie-breaker)  
- Top k frequent elements in a **stream** (online version)  
- K least frequent elements  

---

I can also provide a **ready-to-use C# skeleton** using `PriorityQueue<int,int>` if you want.  

Do you want me to do that next? 
*/
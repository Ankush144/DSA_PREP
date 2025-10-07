using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level2
{
    public class LongestSubstringWithAtMostKDistinctCharacters
    {
        public LongestSubstringWithAtMostKDistinctCharacters(string s, int k)
        {
            var charArr = s.ToCharArray();
            var end = 0;
            var start = 0;
            var maxstart = 0;
            var maxend = 0;
            var maxwindowsize = 0;
            var freqmap = new Dictionary<char, int>();  
            while (end < charArr.Length) 
            {
                if (freqmap.ContainsKey(charArr[end]))
                {
                    freqmap[charArr[end]]++;
                }
                else
                {
                    freqmap.Add(charArr[end],1);
                }
                //shrink the freq map.
                while (freqmap.Count() > k)
                {
                    if (freqmap.ContainsKey(charArr[start]) && freqmap[charArr[start]] > 1)
                    {
                        freqmap[charArr[start]]--;
                    }
                    else if (freqmap.ContainsKey(charArr[start]))
                    {
                        freqmap.Remove(charArr[start]);
                    }
                    start++;
                }

                var windowsize = end - start + 1;
                if (windowsize > maxwindowsize)
                {
                    maxstart = start;
                    maxend = end;
                    maxwindowsize = windowsize;
                }
                end++;
            }
            for (int i=maxstart;i<=maxend;i++)
            {
                Console.Write(charArr[i]);
            }
        }
    }
}
/*Got it 👍 Here’s the **problem statement** for
**“Longest Substring with At Most K Distinct Characters”**:

---

### Problem Statement

Given a string `s` and an integer `k`, find the length of the **longest substring** of `s` that contains **at most `k` distinct characters**.

---

### Example 1

**Input:**

```
s = "eceba", k = 2
```

**Output:**

```
3
```

**Explanation:**
The substring `"ece"` is the longest one with at most 2 distinct characters.

---

### Example 2

**Input:**

```
s = "aa", k = 1
```

**Output:**

```
2
```

**Explanation:**
The substring `"aa"` has only 1 distinct character.

---

### Constraints

* `1 <= s.length <= 10^5`
* `0 <= k <= len(s)`
* `s` consists of English letters.

---

👉 This is a **classic sliding window** problem, similar to what you just solved — except instead of disallowing *any* duplicates, we now allow duplicates but must keep **at most `k` unique characters** in the window.

Do you want me to show you the **sliding window intuition** for this before jumping to code, so it clicks just like the previous one?*/

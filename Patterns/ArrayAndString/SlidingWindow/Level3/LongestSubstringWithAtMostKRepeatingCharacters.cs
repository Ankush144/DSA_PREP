using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level3
{
    public class LongestSubstringWithAtMostKRepeatingCharacters
    {
        public LongestSubstringWithAtMostKRepeatingCharacters(string s,int k)
        {
            var charArr = s.ToCharArray();
            var map = new Dictionary<char, int>();
            var left = 0;
            var right = 0;
            var maxwindowsize = 1;
            var precomputed = new Dictionary<char, int>();
            for (int i=0;i<charArr.Length;i++)
            {
                if (precomputed.ContainsKey(charArr[i])) precomputed[charArr[i]]++;
                else precomputed.Add(charArr[i],1);
            }
            while (right < charArr.Length && left<charArr.Length)
            {
                //dictionary maintain
                if (map.ContainsKey(charArr[right]))
                {
                    map[charArr[right]]++;
                }
                else
                {
                    map.Add(charArr[right], 1);
                }
                if (precomputed[charArr[right]] < k)
                {
                    map = new Dictionary<char, int>();
                    left = right - 1;
                }
                var windowsize = right - left + 1;
                if (windowsize > maxwindowsize)
                {
                    maxwindowsize = windowsize;
                }
                right++;
            }
            //check the dictionary and remove the elements with lesser than k 
            if (maxwindowsize<k) { Console.WriteLine(0); } else Console.WriteLine(maxwindowsize);

        }
    }
}
/*
 Ah! You want the **exact problem statement** for the **sliding window version** — i.e., **Longest Substring with At Most K Repeating Characters**. Here’s a clean one:

---

## **Problem Statement**

**Title:** Longest Substring with At Most K Repeating Characters

**Description:**
Given a string `s` and an integer `k`, return the length of the **longest contiguous substring** of `s` such that **no character appears more than `k` times** in that substring.

If no such substring exists, return `0`.

---

### **Constraints**

* `1 <= s.length <= 10^5`
* `s` consists of lowercase and/or uppercase English letters.
* `1 <= k <= s.length`

---

### **Examples**

#### **Example 1**

**Input:**

```text
s = "aaabbaaac", k = 3
```

**Output:**

```text
5
```

**Explanation:**
The longest substring where no character appears more than 3 times is `"aaabb"` or `"bbaaa"`.

* `'a'` appears ≤ 3
* `'b'` appears ≤ 3

---

#### **Example 2**

**Input:**

```text
s = "aabbcc", k = 2
```

**Output:**

```text
6
```

**Explanation:**
All characters appear at most 2 times → whole string `"aabbcc"` is valid.

---

#### **Example 3**

**Input:**

```text
s = "aaaa", k = 2
```

**Output:**

```text
2
```

**Explanation:**

* `'a'` appears 4 times, but any substring of length 2 is valid (`"aa"`).

---

#### **Example 4**

**Input:**

```text
s = "abcde", k = 1
```

**Output:**

```text
5
```

**Explanation:**
All characters appear exactly once ≤ k → whole string `"abcde"` is valid.

---

This is **perfect for sliding window** because you can maintain a **frequency map** and expand/shrink the window whenever a character exceeds `k`.

---

If you want, I can also **draw a step-by-step sliding window run on `"aaabbaaac"`** using this exact problem statement so you can visualize it fully.

Do you want me to do that?

*/
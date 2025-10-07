using System;
using System.Collections.Generic;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level2
{
    public class PermutationInString
    {
        public PermutationInString(string s1, string s2)
        {
            int start = 0, end = 0;
            int windowsize = 0, windowstart = 0, windowend = 0;

            // Frequency map of s2
            Dictionary<char, int> freqmap = new Dictionary<char, int>();
            for (int i = 0; i < s2.Length; i++)
            {
                if (freqmap.ContainsKey(s2[i]))
                    freqmap[s2[i]]++;
                else
                    freqmap.Add(s2[i], 1);
            }

            // Frequency map of the current window in s1
            Dictionary<char, int> WindowFreqMap = new Dictionary<char, int>();

            while (end < s1.Length)
            {
                if (freqmap.ContainsKey(s1[end]))
                {
                    windowsize++;
                    windowstart = start;
                    windowend = end;

                    if (WindowFreqMap.ContainsKey(s1[end]))
                        WindowFreqMap[s1[end]]++;
                    else
                        WindowFreqMap.Add(s1[end], 1);

                    if (windowsize == s2.Length)
                    {
                        if (AreMapsSatisfied(freqmap, WindowFreqMap))
                        {
                            while (windowsize == s2.Length && AreMapsSatisfied(freqmap, WindowFreqMap))
                            {
                                if (freqmap.ContainsKey(s1[start]))
                                {
                                    windowsize--;
                                    if (WindowFreqMap[s1[start]] > 1)
                                        WindowFreqMap[s1[start]]--;
                                    else
                                        break;
                                }
                                windowend = end;
                                windowstart = start - 1;
                                start++;
                            }
                            break;
                        }
                    }
                }
                else
                {
                    start++;
                }
                end++;
            }

            for (int i = windowstart; i <= windowend; i++)
                Console.Write(s1[i]);
        }

        static bool AreMapsSatisfied(Dictionary<char, int> d1, Dictionary<char, int> d2)
        {
            if (d1.Count != d2.Count)
                return false;

            foreach (var key in d1.Keys)
            {
                if (!d2.ContainsKey(key))
                    return false;
                if (d1[key] > d2[key])
                    return false;
            }

            return true;
        }
    }
}

/*Here’s the **problem statement** for **Permutation in String** (very popular sliding window + frequency map problem, also on LeetCode #567):

---

### 📝 Problem Statement: **Permutation in String**

You are given two strings `s1` and `s2`.

Write a function to return `true` if **any permutation of `s1` is a substring of `s2`**, otherwise return `false`.

In other words, check if `s2` contains a substring that is an anagram of `s1`.

---

### 🔹 Example 1:
**Input:**
```
s1 = "ab", s2 = "eidbaooo"
```

**Output:**
```
true
```

**Explanation:**
`s2` contains `"ba"` which is a permutation of `"ab"`.

---

### 🔹 Example 2:
**Input:**
```
s1 = "ab", s2 = "eidboaoo"
```

**Output:**
```
false
```

**Explanation:**
No permutation of `"ab"` is present as a substring of `s2`.

---

### 🔹 Constraints:
- `1 <= s1.length, s2.length <= 10^4`
- `s1` and `s2` consist of lowercase English letters.

---

👉 This is typically solved with **sliding window + frequency counting (HashMap or array of size 26)**.  

Do you want me to also write out the **sliding window approach explanation** step by step for this one?*/
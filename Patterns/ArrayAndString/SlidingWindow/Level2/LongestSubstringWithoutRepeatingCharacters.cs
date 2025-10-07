using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level2
{
    public class LongestSubstringWithoutRepeatingCharacters
    {
        public LongestSubstringWithoutRepeatingCharacters(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                Console.WriteLine("");
                return;
            }

            var map = new Dictionary<char, int>();
            int start = 0, maxLen = 0, maxStart = 0;

            for (int end = 0; end < str.Length; end++)
            {
                char current = str[end];

                if (map.ContainsKey(current) && map[current] >= start)
                {
                    start = map[current] + 1;
                }

                map[current] = end; // update last seen index

                int windowSize = end - start + 1;
                if (windowSize > maxLen)
                {
                    maxLen = windowSize;
                    maxStart = start;
                }
            }

            string longestSubstring = str.Substring(maxStart, maxLen);
            Console.WriteLine($"Longest substring: {longestSubstring}, Length: {maxLen}");
        }
    }

}
/*Here’s a clear problem statement for **Longest Substring Without Repeating Characters**:

---

### **Problem Statement: Longest Substring Without Repeating Characters**

**Given:**
A string `s` consisting of letters, digits, or symbols.

**Task:**
Find the** length of the longest substring** of `s` in which **all characters are unique** (i.e., no character repeats).

**Examples:**

1. * *Input:** `"abcabcbb"`
   **Output:** `3`
   **Explanation:**The longest substring without repeating characters is `"abc"`.

2. **Input:** `"bbbbb"`
   **Output:** `1`
   **Explanation:**The longest substring without repeating characters is `"b"`.

3. **Input:** `"pwwkew"`
   **Output:** `3`
   **Explanation:**The longest substring without repeating characters is `"wke"`. Note that `"pwke"` is not a substring; characters must be contiguous.

**Constraints:**

* `0 <= s.length <= 10 ^ 5`
* `s` consists of English letters, digits, symbols, and spaces.

**Goal:**
Return the** length of the longest substring** that contains no repeating characters.

---

If you want, I can also **explain how to solve this efficiently using the sliding window pattern**, step by step.

-- approach :: 
Approach (Sliding Window + HashMap of Latest Index)

Use a dictionary to keep track of the latest index of every character.

As you iterate with the end pointer:

If the current character was seen inside the current window (map[current] >= start),
then shrink the window by moving start to map[current] + 1.

Otherwise, the character is either new or from an older window → no need to shrink.

Update the latest index of the current character: map[current] = end.

Compute the current window size: end - start + 1.

If this window is larger than the maxLen, update maxLen.

Continue until the end of the string
*/
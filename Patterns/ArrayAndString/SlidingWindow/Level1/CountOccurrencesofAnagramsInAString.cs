using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level1
{
    public class CountOccurrencesofAnagramsInAString
    {
        public CountOccurrencesofAnagramsInAString(string text, string pattern)
        {
            var patternArr = pattern.ToCharArray();
            var textArr = text.ToCharArray();
            var patternCountDic = new Dictionary<char, int>();
            int k = pattern.Length; //window size
            //counting the pattern characters
            for (int i =0;i<k;i++)
            {
                if (patternCountDic.ContainsKey(patternArr[i]))
                {
                    patternCountDic[patternArr[i]]++;
                }
                else
                {
                    patternCountDic.Add(patternArr[i], 1);
                }
            }
            var windowDic = new Dictionary<char, int>();
            for (int i = 0; i < k; i++)
            {
                if (windowDic.ContainsKey(textArr[i]))
                {
                    windowDic[textArr[i]]++;
                }
                else
                {
                    windowDic.Add(textArr[i], 1);
                }
            }
            //first window
            if (AreDictionariesEqual(patternCountDic, windowDic))
            {
                // this window as a anagram
                Console.WriteLine(string.Join("", windowDic.Keys));
            }

            var start = 0;
            var end = k;
            while (end < textArr.Length)
            {
                //remove first element from last window
                if (windowDic.ContainsKey(textArr[start]))
                {
                    windowDic[textArr[start]]--;
                    if (windowDic[textArr[start]]==0)
                    {
                        windowDic.Remove(textArr[start]);
                    }
                }
                //add last element added to the dictionary
                if (windowDic.ContainsKey(textArr[end]))
                {
                    windowDic[textArr[end]]++;
                }
                else
                {
                    windowDic.Add(textArr[end], 1);
                }

                if (AreDictionariesEqual(patternCountDic,windowDic))
                {
                    Console.WriteLine(string.Join("", windowDic.Keys));
                }
                end++;
                start++;
            }
        }
        bool AreDictionariesEqual(Dictionary<char, int> dict1, Dictionary<char, int> dict2)
        {
            if (dict1.Count != dict2.Count)
                return false;

            foreach (var kvp in dict1)
            {
                if (!dict2.ContainsKey(kvp.Key) || dict2[kvp.Key] != kvp.Value)
                    return false;
            }

            return true;
        }

    }
}
/*Got it 👍 Here’s the **problem statement** for you:

---

### Problem: Count Occurrences of Anagrams in a String

Given two strings, a **text** and a **pattern**, you need to count how many substrings of the text are **anagrams of the pattern**.

#### Example 1

```
Input:  
text = "forxxorfxdofr"
pattern = "for"

Output:
3

Explanation:
The anagrams of "for" are "for", "orf", "rfo".  
They appear in the text as:  
-"for"(at index 0)
- "orf"(at index 5)
- "ofr"(at index 10)
```

---

#### Example 2

```
Input:
text = "aabaabaa"
pattern = "aaba"

Output:
4

Explanation:
The anagrams of "aaba" are: "aaba", "abaa", "baaa".
They appear in the text at positions: 0, 1, 2, 4.
```

---

### Constraints

*1 ≤ | pattern | ≤ | text | ≤ 10 ^ 5
* Both strings contain only lowercase English letters (`a-z`).

---

👉 This is a **Sliding Window + Frequency Counting** problem.
Would you like me to first **explain the approach step by step**, or jump straight into a **C# code solution**?
*/


//vahiyaad solution
/*public CountOccurrencesofAnagramsInAString(string text, string pattern)
{
    var charArr = text.ToCharArray();
    var patternArr = pattern.ToCharArray();
    var allAnagrams = "";
    Dictionary<char, int> chars = new Dictionary<char, int>();
    for (int i = 0; i < patternArr.Length; i++)
    {
        if (chars.Keys.Contains(patternArr[i]))
        {
            chars[patternArr[i]]++;
        }
        else
        {
            chars.Add(patternArr[i], 1);
        }
    }
    int sequenceSize = 0;
    var anagram = "";

    for (int i = 0; i < charArr.Length; i++)
    {
        if (chars.Keys.Contains(charArr[i]))
        {
            anagram += charArr[i];
            sequenceSize++;
            //this forms a pattern, pattern completed
            if (sequenceSize == patternArr.Length)
            {
                //anagram calculation character wise
                Dictionary<char, int> patternCharsDic = new Dictionary<char, int>();
                var anagramArr = anagram.ToCharArray();
                for (int j = 0; j < anagramArr.Length; j++)
                {
                    if (patternCharsDic.Keys.Contains(anagramArr[j]))
                    {
                        patternCharsDic[anagramArr[j]]++;
                    }
                    else
                    {
                        patternCharsDic.Add(anagramArr[j], 1);
                    }
                }
                //one dictionary should map with another 100% 
                //make a loop to check both the dictionaries if not map for a single time false anagram else loop completed true anagram.
                var istrueanagram = true;
                for (int k = 0; k < anagramArr.Length; k++)
                {
                    if (patternCharsDic[anagramArr[k]] != chars[anagramArr[k]])
                    {
                        istrueanagram = false;
                    }
                }
                if (istrueanagram)
                {
                    allAnagrams = allAnagrams + anagram + " ";
                }
            }
        }
        else
        {
            anagram = "";
            sequenceSize = 0;
        }
    }
    Console.WriteLine(allAnagrams);
}*/
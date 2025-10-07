using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.TwoPointers.Level3
{
    public class TrappingRainWater
    {
        public TrappingRainWater(int[] bars)
        {
            //naive approach uses O(n*n)
            /*int SUM = 0;
            for (int i = 1; i < bars.Length - 1; i++)
            {
                int maxleft = 0;
                for (int left = 0; left <= i - 1; left++)
                    maxleft = Math.Max(maxleft, bars[left]);

                int maxright = 0;
                for (int right = i + 1; right < bars.Length; right++)
                    maxright = Math.Max(maxright, bars[right]);

                int water = Math.Min(maxleft, maxright) - bars[i];
                if (water > 0)
                    SUM += water;
            }*/

            //two pointers 
            int left = 0;
            int right = bars.Length-1;
            int leftMax = 0;
            int rightMax = 0;
            var totalSum = 0;
            while (left<right)
            {
                if (bars[left] <= bars[right]) 
                {
                    if (bars[left] >= leftMax)
                    {
                        //this bar is bigger then the leftmax and then the right element, so cannot hold the water, ignore this
                        leftMax = bars[left];
                    }
                    else
                    {
                        //yes this can hold water, subtracing from the leftmax as the leftmax is the smaller one then the right element
                        totalSum = totalSum + (leftMax - bars[left]);
                    }
                    left++;
                }
                else
                {
                    if (bars[right] >= rightMax)
                    {
                        rightMax = bars[right];
                    }
                    else
                    {
                        totalSum = totalSum + (rightMax - bars[right]);
                    }
                    right--;
                }
            }
            Console.WriteLine(totalSum);
        }
    }
}
/*Got it 👍 Here’s the **problem statement for Trapping Rain Water** in simple language:

---

You are given an array of non-negative integers where each element represents the height of a vertical bar.

* Imagine it is raining, and the bars form walls that can trap water between them.
* The width of each bar is **1 unit**.
* Water can only be trapped in a "valley" formed by taller bars on both sides.

👉 Task: Find out how much total water can be trapped between the bars after it rains.

---

Example:

```
Input: [0, 1, 0, 2, 1, 0, 1, 3, 2, 1, 2, 1]
Output: 6
```

Explanation:
Water is trapped above the 0’s and 1’s between taller walls, giving a total of **6 units**.

---

Would you like me to also explain the **different approaches** (brute force, prefix/suffix max, two-pointer) or just keep it as problem statement for now?



//two pointers logic
    -> take two pointers start and end , start = 0 and end = arr.Length-1
       now we have leftmax and rightmax instially set as 0.
       
       first we will see which is bigger ? left element or right element,
                -> if left element is bigger for the right element.
                            - means we have left element help us to trap the water for the right element.
                            - here right element can only trap the water if we have rightmax larger than the right element.
                                so area will be  = rightmax-bars[right]
                            - if we have right element larger than the rightmax , so we cannot save the water using this bar.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.SlidingWindow.Level1
{
    public class MinimumSumSubarraOfSizeK
    {
        public MinimumSumSubarraOfSizeK(int[] arr,int k)
        {
            var lastWindowSum = 0;
            for (int i=0;i<k;i++) { lastWindowSum += arr[i]; }
            var minsum = lastWindowSum;

            int end = k;
            int start = 0;
            while (end<arr.Length)
            {
                var windowSum = lastWindowSum  - arr[start] + arr[end];
                lastWindowSum = windowSum;
                minsum = Math.Min(windowSum,minsum);
                start++;
                end++;
            }
            Console.WriteLine($"The Minimum sum is : {minsum}");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.TwoPointers.Level2
{
    public class SquaresOfSortedArray
    {
        public int[] Arr {  get; set; }
        public SquaresOfSortedArray(int[] arr)
        {
            var left = 0;
            var result = new int[arr.Length]; // extra array
            var right = arr.Length-1;
            var pos = right;
            Arr = arr;
            while (left<right)
            {
                int leftSquare = arr[left] * arr[left];
                int rightSquare = arr[right] * arr[right];
                if (leftSquare > rightSquare)
                {
                    result[pos] = leftSquare;
                    left++;
                }
                else
                {
                    result[pos] = rightSquare;
                    right--;
                }
               pos--;
            }

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
    }
}
/*
   Squares of a sorted array (LeetCode 977)
   Input: [-4,-1,0,3,10] → Output: [0,1,9,16,100]
   Since negatives → largest square comes from edges.
   the above solution uses and extra array, to solve this question withouth an extra array time complexity will increase as this is beign done in O(N)
    while withoth array it will be O(NLogN)
 */
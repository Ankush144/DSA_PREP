using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.TwoPointers.Level2
{
    public class TwoSum
    {
        public int[] Arr { get; set; }
        public int k { get; set; }
        public int[] PairPointers { get; set; }
        public TwoSum(int[] arr,int k)
        {
            Arr = arr;
            this.k = k; 
            PairPointers = new int[2];
            int left = 0;
            int right = Arr.Length-1;

            while (left<right)
            {
                if (Arr[left] + Arr[right] < k)
                {
                    left++;
                }
                else if (Arr[left] + Arr[right] > k)
                {
                    right--;
                }
                else
                {
                    PairPointers[0] = left;
                    PairPointers[1] = right;
                    break;
                }
            }
            Console.WriteLine(Arr[PairPointers[0]]+" "+ Arr[PairPointers[1]]);
        }

    }
}

/*
    Two Sum II – Input array is sorted (LeetCode 167)
    Input: [2,7,11,15], target=9 → Output: [1,2]
    If sum too big → move right pointer left.
    If sum too small → move left pointer right.
 */
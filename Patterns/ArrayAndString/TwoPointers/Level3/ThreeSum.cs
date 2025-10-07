using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.TwoPointers.Level3
{
    public class ThreeSum
    {
        public int[] Arr { get; set; }
        public int[] PairPointers { get; set; }
        public ThreeSum(int[] arr,int k)
        {
            Arr = arr;
            PairPointers = new int[3];
            int i = 0;
            for (i=0;i<arr.Length;i++)
            {
                var TwoSum = k -  arr[i];
                int left = 0;
                int right = Arr.Length - 1;
                while (left < right)
                {
                    if (Arr[left] + Arr[right] < TwoSum)
                    {
                        left++;
                    }
                    else if (Arr[left] + Arr[right] > TwoSum)
                    {
                        right--;
                    }
                    else
                    {
                        PairPointers[0] = left;
                        PairPointers[1] = right;
                        PairPointers[2] = i;
                        break;
                    }
                }
            }
            Console.WriteLine(Arr[PairPointers[0]] + " " + Arr[PairPointers[1]]+" " + Arr[PairPointers[2]]);
        }
    }
}

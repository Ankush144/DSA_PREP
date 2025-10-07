using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.TwoPointers.Level2
{
    public class SortColorsDutchNationalFlag
    {
        public int[] Arr { get; set; }
        public SortColorsDutchNationalFlag(int[] arr)
        {
            int low = 0;
            int mid = 0;
            int high = arr.Length - 1; 
            Arr = arr;
            while (mid <= high)
            {
                if (Arr[mid] == 0)
                {
                    Swap(low, mid);
                    low++;
                    mid++;
                }
                else if (Arr[mid] == 1)
                {
                    mid++;
                }
                else 
                {
                    Swap(mid, high);
                    high--;
                }
            }
            foreach (var item in Arr)
            {
                Console.Write(item + " ");
            }
        }
        private void Swap(int i, int j)
        {
            int temp = Arr[i];
            Arr[i] = Arr[j];
            Arr[j] = temp;
        }
    }
}

/*
    given red (0), white (1), and blue (2).
    nums = [2,0,2,1,1,0] -> [0,0,1,1,2,2]
    nums = [2,0,1] -> [0,1,2]

*/
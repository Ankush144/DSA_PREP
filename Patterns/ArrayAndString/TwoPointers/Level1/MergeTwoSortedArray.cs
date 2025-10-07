using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.TwoPointers.Level1
{
    public class MergeTwoSortedArray
    {
        public int[] MergedArray { get; set; }
        public MergeTwoSortedArray(int[] arr1, int[] arr2)
        {
            MergedArray = new int[arr1.Length + arr2.Length];
            int arr1Pointer = 0;
            int arr2Pointer = 0;
            int biggerArrPointer = 0;
            while (arr1Pointer < arr1.Length && arr2Pointer < arr2.Length)
            {
                if (arr1[arr1Pointer] > arr2[arr2Pointer])
                {
                    MergedArray[biggerArrPointer] = arr2[arr2Pointer];
                    arr2Pointer++;
                }
                else
                {
                    MergedArray[biggerArrPointer] = arr1[arr1Pointer];
                    arr1Pointer++;
                }
                biggerArrPointer++;
            }
            if (arr2Pointer != arr2.Length)
            {
                while (arr2Pointer < arr2.Length)
                {
                    MergedArray[biggerArrPointer] = arr2[arr2Pointer];
                    arr2Pointer++;
                    biggerArrPointer++;
                }
            }
            else if(arr1Pointer != arr1.Length)
            {
                while (arr1Pointer < arr1.Length)
                {
                    MergedArray[biggerArrPointer] = arr1[arr1Pointer];
                    arr1Pointer++;
                    biggerArrPointer++;
                }
            }

            foreach (var item in MergedArray)
            {
                Console.WriteLine(item);
            }
        }
    }
}

/*
    O(N) is the time complexity how ?
    first iterating for either arr1.Length or arr2.Length
    then iterating for either arr1.Length-arr2.Length or arr2.Length-arr1.Length  so in short O(N)
    also think about implace merge
 */
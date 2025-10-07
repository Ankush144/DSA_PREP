using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.TwoPointers.Level1
{
    public class RemoveDuplicatesFromSortedArray
    {
        public int[] Arr { get;set; }
        public RemoveDuplicatesFromSortedArray(int[] arr) 
        {
            int slow = 0;
            int fast = 1;
            Arr = arr;
            while (slow<fast && fast < Arr.Length)
            {
                if (Arr[slow] != Arr[fast])
                {
                    slow++;
                    Arr[slow] = Arr[fast];
                }
                fast++;
            }
            int i = 0;
            while (i<=slow)
            {
                Console.WriteLine(Arr[i]);
                i++;
            }
        }
    }
}

/*
    Remove duplicates from sorted array (LeetCode 26)
    Compact array in-place with one pointer for traversal, one for "placement."


    dry run 
    remove duplicate from sorted array


    [1,1,1,1,3,3,4,4,4,5,6,7,7,9,9,10,11,14,15,17,17]

    [1,3,1,1,3,3,4,4,4,5,6,7,7,9,9,10,11,14,15,17,17]

    slow = 0 arr.slow = 1
    fast = 1 arr.fast = 1


    both are same fast++,

    slow = 0  arr.slow = 1
    fast = 2  arr.fast = 1

    both are same fast++

    slow = 0 arr.slow = 1
    fast = 3 arr.fast = 1

    both are same fast++

    slow = 0 arr.slow= 1
    fast = 4 arr.fast = 3
    both are not same 
		    slow++
		    arr[slow] = arr[fast];
		    fast++

    slow = 1 arr.slow=3
    fast = 5 arr.fast=3

    both are same fast ++

    slow = 1 arr.slow = 3
    fast = 6 arr.fast = 4

    both are not same 
		    slow++
		    arr[slow] = arr[fast]
		    fast++;
    [1,3,4,1,3,3,4,4,4,5,6,7,7,9,9,10,11,14,15,17,17]

    slow = 2 arr.slow=4
    fast = 7 arr.fast = 4

    both are same
                 fast ++

    slow = 2 arr.slow = 4
    fast = 8 arr.fast = 4
    both are same 
	    fast++

    slow = 2 arr.slow = 4
    fast = 9 arr.fast = 5

    both are not same
		    slow++
		    arr[slow] = arr[fast]
		    fast+
    [1,3,4,5,3,3,4,4,4,5,6,7,7,9,9,10,11,14,15,17,17]

    slow = 3 arr.slow = 5
    fast = 10 arr.fast = 6

    both are not same 
		    slow++
		    arr[slow] = arr[fast]
		    fast++
    [1,3,4,5,6,3,4,4,4,5,6,7,7,9,9,10,11,14,15,17,17]

    slow=4 arr.slow = 6
    fast=11 arr.slow = 7
    both are not same
			
    [1,3,4,5,6,7,4,4,4,5,6,7,7,9,9,10,11,14,15,17,17]
	

    slow = 5 arr.slow = 7
    fast = 12 arr.fast = 7
		    fast++

    slow = 5 arr.slow = 7
    fast = 

    .. after this much dry runs, i understand that this is a simple problem
*/

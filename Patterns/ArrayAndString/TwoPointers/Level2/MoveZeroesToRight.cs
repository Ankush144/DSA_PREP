using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.TwoPointers.Level2
{
    public class MoveZeroesToRight
    {
        public int[] Arr { get; set; }
        public MoveZeroesToRight(int[] arr)
        {
            Arr = arr;
            int left = 0;
            int right = 1;
            while (right < Arr.Length)
            {
                if (Arr[left] == 0)
                {
                    if (Arr[right] != 0)
                    {
                        int temp = Arr[left];
                        Arr[left] = Arr[right];
                        Arr[right] = temp;
                        left++;
                    }
                }
                else
                {
                    left++;
                }
                right++;
            }
            foreach (var item in Arr)
            {
                Console.WriteLine(item);
            }
        }
    }
}

/*
    writing my intuition
    -> for left make it 0
    -> for right make it left+1 , pointing to the second number
    
    see for left we have 0 ? if we have 0 we want rightpointer to find the next digit to swap with this 0.
    so we are asking right to increment itself and keeping left static(not incrementing) until rightpointer finds us a value to swap with the value at
    the left pointer. if rightpointer finds the value that is!=0 when leftpointer pointing a value 0 , we swap it!!
    else if left pointer is not pointing a value 0 then we will ask left pointer to find the next 0 so that right can find the next value after it to swap with it.
*/
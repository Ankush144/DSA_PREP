using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.TwoPointers.Level1
{
    public class Palindrome
    {
        public bool IsPalindrome { get; set; }
        public string Str { get; set; }
        public Palindrome(string str) 
        {
            Str = str;
            IsPalindrome = true; //assuming the string is a palindrome
            int left = 0;
            int right = Str.Count()-1;
            while (left<right)
            {
                if (Str[left] != Str[right])
                {
                    IsPalindrome = false;
                    break;
                }
                left++;
                right--;
            }
            if (IsPalindrome)
            {
                Console.WriteLine("The String is Palindrome");
            }
            else
            {
                Console.WriteLine("The String is Not Palindrome");
            }
        }
    }
}
/*
Check if a string is a palindrome
Input: "racecar" → Output: true
Pointers: 
        left = 0, right = n-1, move inward.
*/
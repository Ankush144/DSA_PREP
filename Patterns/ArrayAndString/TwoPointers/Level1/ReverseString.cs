using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.ArrayAndString.TwoPointers.Level1
{
    public class ReverseString
    {
        public string Str { get; set; }
        public ReverseString(string str)
        {
            Str = str;
            int left = 0;
            int right = Str.Length-1;
            var charArr = Str.ToCharArray();
            while (left < right)
            {
                //swap
                var temp = charArr[left];
                charArr[left] = charArr[right];
                charArr[right] = temp;
                left++;
                right--;
            }
            Console.WriteLine(new string(charArr));
        }
    }
}
/*
    Reverse a string / reverse array in-place
    Input: ['h','e','l','l','o'] → Output: ['o','l','l','e','h']
    Swap s[left] and s[right].
 */
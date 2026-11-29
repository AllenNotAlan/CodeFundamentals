using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace CodeFundamentals;

public class TwoPointerSolutions
{
    /// <summary>
    /// Returns true if the sum of two elements in the sorted array returns the target
    /// </summary>
    /// <param name="array"></param>
    /// <param name="target"></param>
    /// <returns></returns>
    public static bool ReturnIfTwoValuesReturnTarget(int[] array, int target)
    {
        //create two pointers
        int start = 0;
        int end = array.Length - 1;

        while (start < end)
        {

            int sum = array[start] + array[end];
            //if x + y = target
            if (sum == target)
            {
                return true;
            }
            //if sum is less than target then move the start towards right
            //(remember the array is sorted, therefore moving this forward increases the number)
            else if (sum < target) 
            {
                start++;
            }
            //if sum is greater than the target then move end towards left
            //array is sorted, therefore moving this to the left decreases the number
            else
            {
                end--;
            }
        }

        return false;
    }

    public static bool IsPalindrome_TwoPointer(string input)
    {
        var sanatisedString = Regex.Replace(input, @"[^a-zA-Z]", string.Empty);
        
        char[] charArray = sanatisedString.ToLowerInvariant().ToCharArray();
        
        int start = 0;
        int end = charArray.Length - 1;

        while (start < end)
        {
            if (charArray[start] != charArray[end])
            {
                return false;
            }

            start++;
            end--;
        }
        
        return true;
    }
}

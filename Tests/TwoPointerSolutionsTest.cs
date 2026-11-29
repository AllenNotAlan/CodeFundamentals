using Xunit;
using CodeFundamentals;

namespace CodeFundamentals.Tests
{
    public class TwoPointerSolutionsTest
    {
        [Fact]
        public void ReturnTrueIfTargetMet_ReturnTrue()
        {
            //arrange
            int[] input = { 1, 2, 3, 4 };
            int target = 5;
            
            //act
            bool result = TwoPointerSolutions.ReturnIfTwoValuesReturnTarget(input, target);

            //assert
            Assert.Equal(expected: true, result);
     
        }

        [Fact]
        public void ReturnTrueIfPalindrome_ReturnTrue()
        {
            //arrange
            string input = "A man, a plan, a canal: Panama";
            bool expected = true;
            
            //act
            bool result = TwoPointerSolutions.IsPalindrome_TwoPointer(input);
            
            //assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void ReturnTrueIfPalindrome_ReturnFalse()
        {
            //arrange
            var input = "This is not a?? palindrome!!";
            bool expected = false;
            
            //act
            var result = TwoPointerSolutions.IsPalindrome_TwoPointer(input);
            
            //assert
            Assert.Equal(expected, result);
        }


    }
    
}

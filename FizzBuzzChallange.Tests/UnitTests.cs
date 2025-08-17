using FizzBuzzChallanges;
using Xunit;

namespace FizzBuzzChallange.Tests
{
    public class UnitTests
    {
        [Fact]
        public void Testing()
        {
            var res = new Divisible();
            var actual=res.DivisibleBy(7);
        
            Assert.NotNull(actual);
        }
        
        [Theory]
    [InlineData(15,"fizzbuzz")]
    [InlineData(5,"buzz")]
    [InlineData(3,"fizz")]
    [InlineData(27,"fizz")]
    [InlineData(25,"buzz")]
    [InlineData(0,"0 is Not Divisible")]
    [InlineData(7,"Not Divisible by 3 or 5")]
    [InlineData(13,"Not Divisible by 3 or 5")]
   
    
        public void ResultTest(int number, string expected)
        {
            var res = new Divisible();
            var actual=res.DivisibleBy(number);

            Assert.Equal(actual, expected);
        }
    }
}


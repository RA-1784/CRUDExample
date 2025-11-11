using System.Diagnostics.CodeAnalysis;
using Xunit;

namespace CRUDTests
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            //Arrange :Delcaring variables
            MyTests mm = new MyTests();
            int input1 = 10, input2 = 5;
            int expected = 15;

            //Act:Expected value
          int actual=  mm.Add(input1, input2);
          
            
            //Assert:compare expected value with actual value
            Assert.Equal(expected, actual);
        }
    }
}